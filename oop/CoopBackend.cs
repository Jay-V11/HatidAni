// ================= FILE: CoopBackend.cs =================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    public class BaseTransactionForm : Form
    {
        public virtual void ProcessSubmit() { }
    }

    public class CoopRepository
    {
        public bool SaveProduceBatch(ProduceBatch batch)
        {
            if (batch == null) return false;
            AppDatabase.InsertOrUpdateBatch(batch);
            return true;
        }

        public bool SaveVendorOrder(VendorPreOrder order)
        {
            if (order == null) return false;
            AppDatabase.InsertVendorOrder(order);
            return true;
        }

        public bool SaveAllocations(DispatchAllocationRecord allocation, FarmerPayoutLedger payout)
        {
            if (allocation == null || payout == null) return false;
            AppDatabase.InsertDispatchAndPayout(allocation, payout);
            return true;
        }

        public int RemoveInactiveMembers(int maxInactiveDays = 90)
        {
            var farmers = AppDatabase.Farmers;
            var vendors = AppDatabase.Vendors;
            int deactivated = 0;

            foreach (var f in farmers)
            {
                if (!f.CheckInactivity(maxInactiveDays))
                {
                    AppDatabase.DeactivateUser(f);
                    deactivated++;
                }
            }

            foreach (var v in vendors)
            {
                if (!v.CheckInactivity(maxInactiveDays))
                {
                    AppDatabase.DeactivateUser(v);
                    deactivated++;
                }
            }

            if (AppDatabase.CurrentUser != null && !AppDatabase.CurrentUser.IsActiveMember)
            {
                AppDatabase.CurrentUser = null;
            }

            return deactivated;
        }
    }

    public class QCIController
    {
        private readonly CoopRepository _repository;

        public QCIController(CoopRepository repository)
        {
            _repository = repository;
        }

        public QCInspectionRecord ProcessInspection(
            ProduceBatch batch,
            string adminUsername,
            int visualScore,
            string firmnessCheck,
            decimal defectSpoilagePercent,
            bool isApproved,
            string rejectionReason = "")
        {
            string evaluatedGrade = AppDatabase.EvaluateQualityGrade(
                visualScore,
                firmnessCheck,
                defectSpoilagePercent,
                out string evaluationBasis);

            if (!isApproved || evaluatedGrade == "Rejected")
            {
                isApproved = false;
                evaluatedGrade = "Rejected";
                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    rejectionReason = $"Failed QCI ({evaluationBasis}).";
                }
                batch.CancelBatch(rejectionReason);
            }

            decimal srp = isApproved
                ? AppDatabase.ComputeSRPByGrade(batch.Category, evaluatedGrade)
                : 0m;

            var record = new QCInspectionRecord
            {
                InventoryId = batch.BatchID,
                AdminUsername = adminUsername,
                VisualScore = visualScore,
                FirmnessCheck = firmnessCheck,
                DefectSpoilagePercent = Math.Round(defectSpoilagePercent, 1),
                Status = isApproved ? "Approved" : "Rejected",
                AssignedGrade = evaluatedGrade,
                SuggestedRetailPrice = srp,
                RejectionReason = isApproved ? string.Empty : batch.CancellationReason,
                InspectedAt = DateTime.Now
            };

            AppDatabase.InsertQciRecord(batch, record);
            return record;
        }
    }

    public class DispatchMatching
    {
        private readonly CoopRepository _repository;

        public string AllocationId { get; private set; } = string.Empty;
        public decimal DaPriceBenchmark { get; private set; }

        public DispatchMatching(CoopRepository repository)
        {
            _repository = repository;
        }

        public bool ProcessDispatch(ProduceBatch batch, VendorPreOrder order, string adminUsername)
        {
            if (batch == null || order == null)
                throw new ArgumentException("Both a Vendor Preorder and an Approved Batch must be selected.");

            var qci = AppDatabase.GetLatestQCI(batch.BatchID);
            if (qci == null || qci.Status != "Approved" || batch.IsCancelled)
                throw new InvalidOperationException("Only QCI-Approved, active batches can be dispatched.");

            if (!batch.Variety.Equals(order.RequestedCrop, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Crop mismatch: Order requests '{order.RequestedCrop}', but selected batch is '{batch.Variety}'.");

            if (order.RequestedWeight <= 0 || order.RequestedWeight > batch.WeightKg)
                throw new InvalidOperationException($"Insufficient batch stock ({batch.WeightKg} kg available for {order.RequestedWeight} kg preorder).");

            if (batch.GetRemainingDays() <= 0)
                throw new InvalidOperationException($"Batch {batch.BatchID} has expired (0 remaining shelf-life days).");

            DaPriceBenchmark = qci.SuggestedRetailPrice;
            batch.WeightKg -= order.RequestedWeight;
            order.OrderStatus = "Allocated";

            var allocation = new DispatchAllocationRecord
            {
                InventoryId = batch.BatchID,
                OrderId = order.OrderID,
                AdminUsername = adminUsername,
                DispatchedAt = DateTime.Now
            };

            decimal totalPayout = Math.Round(order.RequestedWeight * DaPriceBenchmark, 2);
            var payout = new FarmerPayoutLedger
            {
                FarmerUsername = batch.FarmerUsername,
                FarmerName = batch.FarmerName,
                PayerUsername = adminUsername,
                OrderId = order.OrderID,
                TotalAmount = totalPayout,
                PaymentStatus = "Pending"
            };

            bool ok = _repository.SaveAllocations(allocation, payout);
            AllocationId = allocation.AllocationId;
            order.AllocationId = allocation.AllocationId;
            return ok;
        }
    }

    // =========================================================================
    // MYSQL DATABASE LAYER (Replaces In-Memory Placeholders)
    // =========================================================================
    public static class AppDatabase
    {
        public static string ConnectionString { get; set; } =
            "Server=localhost;Port=3306;Database=PROJECT;Uid=root;Pwd=123456789;";

        public static UserAccount? CurrentUser { get; set; }

        // Persistent Vendor Cart across ShopForm <-> CheckoutForm navigation (BatchID -> QuantityKg)
        public static Dictionary<string, int> VendorCart { get; } =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private static MySqlConnection OpenConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private static int ParseNumericId(string formattedId, string prefix)
        {
            if (string.IsNullOrWhiteSpace(formattedId)) return 0;
            string digits = formattedId.Replace(prefix, "", StringComparison.OrdinalIgnoreCase).Trim();
            return int.TryParse(digits, out int val) ? val : 0;
        }

        // =====================================================================
        // LIVE MYSQL QUERIES (Farmers, Vendors, Admins, Inventory, QCI, Orders, Dispatch, Payouts)
        // =====================================================================
        public static List<Farmer> Farmers
        {
            get
            {
                var list = new List<Farmer>();
                using var conn = OpenConnection();
                using var cmd = new MySqlCommand(
                    "SELECT farmer_id, username, name, email, password, backup_password, contact_no, farm_name, location, years_farming, credit_balance, must_change_password, is_active, last_online FROM farmer WHERE is_active = 1",
                    conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Farmer
                    {
                        DbId = r.GetInt32("farmer_id"),
                        Username = r.GetString("username"),
                        Name = r.GetString("name"),
                        Email = r.GetString("email"),
                        Password = r.GetString("password"),
                        BackupPassword = r.GetString("backup_password"),
                        ContactNo = r.GetString("contact_no"),
                        FarmName = r.GetString("farm_name"),
                        Address = r.GetString("location"),
                        YearsOfBeingAFarmer = r.GetInt32("years_farming"),
                        CreditBalance = r.GetDecimal("credit_balance"),
                        MustChangePassword = r.GetBoolean("must_change_password"),
                        IsActiveMember = r.GetBoolean("is_active"),
                        LastLoginDate = r.GetDateTime("last_online")
                    });
                }
                return list;
            }
        }

        public static List<Vendor> Vendors
        {
            get
            {
                var list = new List<Vendor>();
                using var conn = OpenConnection();
                using var cmd = new MySqlCommand(
                    "SELECT vendor_id, username, name, email, password, backup_password, contact_no, market_location, stall_name, must_change_password, is_active, last_online FROM vendor WHERE is_active = 1",
                    conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    string loc = r.GetString("market_location");
                    list.Add(new Vendor
                    {
                        DbId = r.GetInt32("vendor_id"),
                        Username = r.GetString("username"),
                        Name = r.GetString("name"),
                        Email = r.GetString("email"),
                        Password = r.GetString("password"),
                        BackupPassword = r.GetString("backup_password"),
                        ContactNo = r.GetString("contact_no"),
                        MarketLocation = loc,
                        Address = loc,
                        StallName = r.GetString("stall_name"),
                        MustChangePassword = r.GetBoolean("must_change_password"),
                        IsActiveMember = r.GetBoolean("is_active"),
                        LastLoginDate = r.GetDateTime("last_online")
                    });
                }
                return list;
            }
        }

        public static List<Admin> Admins
        {
            get
            {
                var list = new List<Admin>();
                using var conn = OpenConnection();
                using var cmd = new MySqlCommand(
                    "SELECT admin_id, username, name, email, password, backup_password, contact_no, address, department, must_change_password, is_active, last_online FROM admin WHERE is_active = 1",
                    conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Admin
                    {
                        DbId = r.GetInt32("admin_id"),
                        Username = r.GetString("username"),
                        Name = r.GetString("name"),
                        Email = r.GetString("email"),
                        Password = r.GetString("password"),
                        BackupPassword = r.GetString("backup_password"),
                        ContactNo = r.GetString("contact_no"),
                        Address = r.GetString("address"),
                        Department = r.GetString("department"),
                        MustChangePassword = r.GetBoolean("must_change_password"),
                        IsActiveMember = r.GetBoolean("is_active"),
                        LastLoginDate = r.GetDateTime("last_online")
                    });
                }
                return list;
            }
        }

        public static List<ProduceBatch> Inventory
        {
            get
            {
                var list = new List<ProduceBatch>();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT i.inventory_id, f.username AS farmer_username, f.name AS farmer_name,
                           i.crop_type, i.variety_name, i.weight, i.harvest_date,
                           i.shelf_life_days, i.is_cured, i.moisture_percent,
                           i.is_cancelled, i.cancellation_reason
                    FROM inventory i
                    JOIN farmer f ON i.farmer_id = f.farmer_id
                    ORDER BY i.inventory_id ASC";
                using var cmd = new MySqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int invId = r.GetInt32("inventory_id");
                    string batchId = $"INV-{invId}";
                    string fUser = r.GetString("farmer_username");
                    string fName = r.GetString("farmer_name");
                    string cropType = r.GetString("crop_type");
                    string variety = r.GetString("variety_name");
                    decimal weight = r.GetDecimal("weight");
                    DateTime harvestDate = r.GetDateTime("harvest_date");
                    int shelfLife = r.GetInt32("shelf_life_days");

                    ProduceBatch batch = cropType switch
                    {
                        "Root Crops" => new RootCrop(
                            batchId, fUser, fName, variety, weight, harvestDate,
                            !r.IsDBNull(r.GetOrdinal("is_cured")) && r.GetBoolean("is_cured")),
                        "Grains" => new GrainCrop(
                            batchId, fUser, fName, variety, weight, harvestDate,
                            r.IsDBNull(r.GetOrdinal("moisture_percent")) ? 12.0m : r.GetDecimal("moisture_percent")),
                        _ => new PerishableCrop(batchId, fUser, fName, variety, weight, harvestDate, shelfLife)
                    };

                    batch.DbId = invId;
                    batch.IsCancelled = r.GetBoolean("is_cancelled");
                    batch.CancellationReason = r.IsDBNull(r.GetOrdinal("cancellation_reason"))
                   ? string.Empty
                   : r.GetString("cancellation_reason");
                    list.Add(batch);
                }
                return list;
            }
        }

        public static List<QCInspectionRecord> QCIHistory
        {
            get
            {
                var list = new List<QCInspectionRecord>();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT q.inspection_id, q.inventory_id, a.username AS admin_username,
                           q.visual_score, q.firmness_check, q.defect_spoilage_percent,
                           q.QCI_status, q.quality_grade, q.suggested_retail_price,
                           q.review, q.inspected_at
                    FROM qcinspection q
                    JOIN admin a ON q.admin_id = a.admin_id
                    ORDER BY q.inspection_id ASC";
                using var cmd = new MySqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int inspId = r.GetInt32("inspection_id");
                    list.Add(new QCInspectionRecord
                    {
                        DbId = inspId,
                        InspectionId = $"QCI-{inspId:D3}",
                        InventoryId = $"INV-{r.GetInt32("inventory_id")}",
                        AdminUsername = r.GetString("admin_username"),
                        VisualScore = r.GetInt32("visual_score"),
                        FirmnessCheck = r.GetString("firmness_check"),
                        DefectSpoilagePercent = r.GetDecimal("defect_spoilage_percent"),
                        Status = r.GetString("QCI_status"),
                        AssignedGrade = r.GetString("quality_grade"),
                        SuggestedRetailPrice = r.GetDecimal("suggested_retail_price"),
                        RejectionReason = r.IsDBNull(r.GetOrdinal("review"))
                            ? string.Empty
                            : r.GetString("review"),
                        InspectedAt = r.GetDateTime("inspected_at")
                    });
                }
                return list;
            }
        }

        public static List<VendorPreOrder> VendorOrders
        {
            get
            {
                var list = new List<VendorPreOrder>();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT o.order_id, v.username AS vendor_username, v.stall_name,
                           o.requested_crop, o.requested_weight, o.unit_price, o.total_amount,
                           o.payment_term, o.date_ordered, o.eta, o.order_status, o.payment_status,
                           o.cancellation_reason,
                           (SELECT detail_id FROM order_details od WHERE od.order_id = o.order_id LIMIT 1) AS detail_id
                    FROM orders o
                    JOIN vendor v ON o.vendor_id = v.vendor_id
                    ORDER BY o.order_id ASC";
                using var cmd = new MySqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int ordId = r.GetInt32("order_id");
                    int? detId = r.IsDBNull(r.GetOrdinal("detail_id")) ? null : r.GetInt32("detail_id");
                    list.Add(new VendorPreOrder
                    {
                        DbId = ordId,
                        OrderID = $"ORD-{ordId}",
                        VendorUsername = r.GetString("vendor_username"),
                        StallName = r.GetString("stall_name"),
                        RequestedCrop = r.GetString("requested_crop"),
                        RequestedWeight = r.GetDecimal("requested_weight"),
                        UnitPrice = r.GetDecimal("unit_price"),
                        TotalAmount = r.GetDecimal("total_amount"),
                        PaymentTerm = r.GetString("payment_term"),
                        DateOrdered = r.GetDateTime("date_ordered"),
                        Eta = r.GetDateTime("eta"),
                        OrderStatus = r.GetString("order_status"),
                        PaymentStatus = r.GetString("payment_status"),
                        CancellationReason = r.IsDBNull(r.GetOrdinal("cancellation_reason"))
                            ? string.Empty
                            : r.GetString("cancellation_reason"),
                        AllocationId = detId.HasValue ? $"ALC-{detId.Value:D3}" : string.Empty
                    });
                }
                return list;
            }
        }

        public static List<DispatchAllocationRecord> DispatchHistory
        {
            get
            {
                var list = new List<DispatchAllocationRecord>();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT od.detail_id, od.inventory_id, od.order_id, a.username AS admin_username, od.dispatched_at
                    FROM order_details od
                    JOIN admin a ON od.admin_id = a.admin_id
                    ORDER BY od.detail_id ASC";
                using var cmd = new MySqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int detId = r.GetInt32("detail_id");
                    list.Add(new DispatchAllocationRecord
                    {
                        DbId = detId,
                        AllocationId = $"ALC-{detId:D3}",
                        InventoryId = $"INV-{r.GetInt32("inventory_id")}",
                        OrderId = $"ORD-{r.GetInt32("order_id")}",
                        AdminUsername = r.GetString("admin_username"),
                        DispatchedAt = r.GetDateTime("dispatched_at")
                    });
                }
                return list;
            }
        }

        public static List<FarmerPayoutLedger> PayoutLedgers
        {
            get
            {
                var list = new List<FarmerPayoutLedger>();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT p.payment_id, p.detail_id, f.username AS farmer_username, f.name AS farmer_name,
                           a.username AS payer_username, od.order_id, p.total_amount, p.payment_status
                    FROM payment p
                    JOIN farmer f ON p.farmer_id = f.farmer_id
                    JOIN admin a ON p.admin_id = a.admin_id
                    JOIN order_details od ON p.detail_id = od.detail_id
                    ORDER BY p.payment_id ASC";
                using var cmd = new MySqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int payId = r.GetInt32("payment_id");
                    list.Add(new FarmerPayoutLedger
                    {
                        DbId = payId,
                        PayoutId = $"PAY-{payId}",
                        AllocationId = $"ALC-{r.GetInt32("detail_id"):D3}",
                        FarmerUsername = r.GetString("farmer_username"),
                        FarmerName = r.GetString("farmer_name"),
                        PayerUsername = r.GetString("payer_username"),
                        OrderId = $"ORD-{r.GetInt32("order_id")}",
                        TotalAmount = r.GetDecimal("total_amount"),
                        PaymentStatus = r.GetString("payment_status")
                    });
                }
                return list;
            }
        }

        // =====================================================================
        // WRITE / MUTATION OPERATIONS (MySQL INSERT / UPDATE)
        // =====================================================================
        public static void RegisterFarmer(Farmer farmer)
        {
            using var conn = OpenConnection();
            const string sql = @"
                INSERT INTO farmer (username, name, email, password, backup_password, contact_no, farm_name, location, years_farming, last_online)
                VALUES (@u, @n, @e, @p, @bp, @c, @fn, @loc, @yrs, NOW())";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", farmer.Username);
            cmd.Parameters.AddWithValue("@n", farmer.Name);
            cmd.Parameters.AddWithValue("@e", farmer.Email);
            cmd.Parameters.AddWithValue("@p", farmer.Password);
            cmd.Parameters.AddWithValue("@bp", farmer.BackupPassword);
            cmd.Parameters.AddWithValue("@c", farmer.ContactNo);
            cmd.Parameters.AddWithValue("@fn", farmer.FarmName);
            cmd.Parameters.AddWithValue("@loc", farmer.Address);
            cmd.Parameters.AddWithValue("@yrs", farmer.YearsOfBeingAFarmer);
            cmd.ExecuteNonQuery();
            farmer.DbId = (int)cmd.LastInsertedId;
        }

        public static void RegisterVendor(Vendor vendor)
        {
            using var conn = OpenConnection();
            const string sql = @"
                INSERT INTO vendor (username, name, email, password, backup_password, contact_no, market_location, stall_name, last_online)
                VALUES (@u, @n, @e, @p, @bp, @c, @loc, @sn, NOW())";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", vendor.Username);
            cmd.Parameters.AddWithValue("@n", vendor.Name);
            cmd.Parameters.AddWithValue("@e", vendor.Email);
            cmd.Parameters.AddWithValue("@p", vendor.Password);
            cmd.Parameters.AddWithValue("@bp", vendor.BackupPassword);
            cmd.Parameters.AddWithValue("@c", vendor.ContactNo);
            cmd.Parameters.AddWithValue("@loc", vendor.MarketLocation);
            cmd.Parameters.AddWithValue("@sn", vendor.StallName);
            cmd.ExecuteNonQuery();
            vendor.DbId = (int)cmd.LastInsertedId;
        }

        public static void UpdateUserLoginAndStatus(UserAccount user)
        {
            string table = user.Role switch
            {
                UserRole.Farmer => "farmer",
                UserRole.Vendor => "vendor",
                _ => "admin"
            };
            using var conn = OpenConnection();
            using var cmd = new MySqlCommand(
                $"UPDATE {table} SET last_online = @lo, is_active = @act WHERE username = @u", conn);
            cmd.Parameters.AddWithValue("@lo", user.LastLoginDate);
            cmd.Parameters.AddWithValue("@act", user.IsActiveMember ? 1 : 0);
            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.ExecuteNonQuery();
        }

        public static void DeactivateUser(UserAccount user)
        {
            user.IsActiveMember = false;
            UpdateUserLoginAndStatus(user);
        }

        public static void UpdateUserPassword(UserAccount user, string newPassword, bool mustChange)
        {
            user.Password = newPassword;
            user.MustChangePassword = mustChange;

            string table = user.Role switch
            {
                UserRole.Farmer => "farmer",
                UserRole.Vendor => "vendor",
                _ => "admin"
            };
            using var conn = OpenConnection();
            using var cmd = new MySqlCommand(
                $"UPDATE {table} SET password = @p, must_change_password = @mc WHERE username = @u", conn);
            cmd.Parameters.AddWithValue("@p", newPassword);
            cmd.Parameters.AddWithValue("@mc", mustChange ? 1 : 0);
            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.ExecuteNonQuery();
        }

        public static void SaveUserProfile(UserAccount user)
        {
            using var conn = OpenConnection();
            if (user is Farmer f)
            {
                const string sql = @"
                    UPDATE farmer
                    SET name = @n, farm_name = @fn, location = @loc, contact_no = @c, email = @e, password = @p
                    WHERE username = @u";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", f.Name);
                cmd.Parameters.AddWithValue("@fn", f.FarmName);
                cmd.Parameters.AddWithValue("@loc", f.Address);
                cmd.Parameters.AddWithValue("@c", f.ContactNo);
                cmd.Parameters.AddWithValue("@e", f.Email);
                cmd.Parameters.AddWithValue("@p", f.Password);
                cmd.Parameters.AddWithValue("@u", f.Username);
                cmd.ExecuteNonQuery();
            }
            else if (user is Vendor v)
            {
                const string sql = @"
                    UPDATE vendor
                    SET name = @n, stall_name = @sn, market_location = @loc, contact_no = @c, email = @e, password = @p
                    WHERE username = @u";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", v.Name);
                cmd.Parameters.AddWithValue("@sn", v.StallName);
                cmd.Parameters.AddWithValue("@loc", v.MarketLocation);
                cmd.Parameters.AddWithValue("@c", v.ContactNo);
                cmd.Parameters.AddWithValue("@e", v.Email);
                cmd.Parameters.AddWithValue("@p", v.Password);
                cmd.Parameters.AddWithValue("@u", v.Username);
                cmd.ExecuteNonQuery();
            }
            else if (user is Admin a)
            {
                const string sql = @"
                    UPDATE admin
                    SET name = @n, department = @dep, address = @addr, contact_no = @c, email = @e, password = @p
                    WHERE username = @u";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", a.Name);
                cmd.Parameters.AddWithValue("@dep", a.Department);
                cmd.Parameters.AddWithValue("@addr", a.Address);
                cmd.Parameters.AddWithValue("@c", a.ContactNo);
                cmd.Parameters.AddWithValue("@e", a.Email);
                cmd.Parameters.AddWithValue("@p", a.Password);
                cmd.Parameters.AddWithValue("@u", a.Username);
                cmd.ExecuteNonQuery();
            }
        }

        public static void InsertOrUpdateBatch(ProduceBatch batch)
        {
            using var conn = OpenConnection();
            int existingId = ParseNumericId(batch.BatchID, "INV-");

            if (existingId > 0 && batch.DbId > 0)
            {
                const string upd = @"
                    UPDATE inventory
                    SET weight = @w, is_cancelled = @ic, cancellation_reason = @cr
                    WHERE inventory_id = @id";
                using var cmd = new MySqlCommand(upd, conn);
                cmd.Parameters.AddWithValue("@w", batch.WeightKg);
                cmd.Parameters.AddWithValue("@ic", batch.IsCancelled ? 1 : 0);
                cmd.Parameters.AddWithValue("@cr", batch.CancellationReason);
                cmd.Parameters.AddWithValue("@id", batch.DbId);
                cmd.ExecuteNonQuery();
                return;
            }

            const string sql = @"
                INSERT INTO inventory (farmer_id, crop_type, variety_name, weight, harvest_date, expiry_date, shelf_life_days, is_cured, moisture_percent, prices)
                VALUES (
                    (SELECT farmer_id FROM farmer WHERE username = @fu LIMIT 1),
                    @ct, @vn, @w, @hd, @ed, @sl, @cured, @moist, 0.00
                )";
            using var insCmd = new MySqlCommand(sql, conn);
            insCmd.Parameters.AddWithValue("@fu", batch.FarmerUsername);
            insCmd.Parameters.AddWithValue("@ct", batch.Category);
            insCmd.Parameters.AddWithValue("@vn", batch.Variety);
            insCmd.Parameters.AddWithValue("@w", batch.WeightKg);
            insCmd.Parameters.AddWithValue("@hd", batch.HarvestDate.Date);
            insCmd.Parameters.AddWithValue("@ed", batch.ExpiryDate.Date);
            insCmd.Parameters.AddWithValue("@sl", batch.ShelfLifeDays);
            insCmd.Parameters.AddWithValue("@cured", batch is RootCrop rc ? (rc.IsCured ? 1 : 0) : DBNull.Value);
            insCmd.Parameters.AddWithValue("@moist", batch is GrainCrop gc ? gc.MoisturePercent : DBNull.Value);
            insCmd.ExecuteNonQuery();

            batch.DbId = (int)insCmd.LastInsertedId;
            batch.BatchID = $"INV-{batch.DbId}";
        }

        public static void InsertQciRecord(ProduceBatch batch, QCInspectionRecord record)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();

            int invId = ParseNumericId(batch.BatchID, "INV-");

            const string insQci = @"
                INSERT INTO qcinspection (inventory_id, admin_id, quality_grade, visual_score, firmness_check, defect_spoilage_percent, QCI_status, suggested_retail_price, review, inspected_at)
                VALUES (
                    @invId,
                    (SELECT admin_id FROM admin WHERE username = @au LIMIT 1),
                    @grade, @score, @firm, @defect, @status, @srp, @rev, @at
                )";
            using (var cmd = new MySqlCommand(insQci, conn, tx))
            {
                cmd.Parameters.AddWithValue("@invId", invId);
                cmd.Parameters.AddWithValue("@au", record.AdminUsername);
                cmd.Parameters.AddWithValue("@grade", record.AssignedGrade);
                cmd.Parameters.AddWithValue("@score", record.VisualScore);
                cmd.Parameters.AddWithValue("@firm", record.FirmnessCheck);
                cmd.Parameters.AddWithValue("@defect", record.DefectSpoilagePercent);
                cmd.Parameters.AddWithValue("@status", record.Status);
                cmd.Parameters.AddWithValue("@srp", record.SuggestedRetailPrice);
                cmd.Parameters.AddWithValue("@rev", record.RejectionReason);
                cmd.Parameters.AddWithValue("@at", record.InspectedAt);
                cmd.ExecuteNonQuery();
                record.DbId = (int)cmd.LastInsertedId;
                record.InspectionId = $"QCI-{record.DbId:D3}";
            }

            const string updInv = @"
                UPDATE inventory
                SET prices = @srp, is_cancelled = @ic, cancellation_reason = @cr
                WHERE inventory_id = @invId";
            using (var cmd2 = new MySqlCommand(updInv, conn, tx))
            {
                cmd2.Parameters.AddWithValue("@srp", record.SuggestedRetailPrice);
                cmd2.Parameters.AddWithValue("@ic", batch.IsCancelled ? 1 : 0);
                cmd2.Parameters.AddWithValue("@cr", batch.CancellationReason);
                cmd2.Parameters.AddWithValue("@invId", invId);
                cmd2.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public static void InsertVendorOrder(VendorPreOrder order)
        {
            using var conn = OpenConnection();
            const string sql = @"
                INSERT INTO orders (vendor_id, requested_crop, requested_weight, unit_price, total_amount, payment_term, date_ordered, eta, order_status, payment_status)
                VALUES (
                    (SELECT vendor_id FROM vendor WHERE username = @vu LIMIT 1),
                    @crop, @weight, @up, @tot, 'COD', @do, @eta, @os, 'COD - On Delivery'
                )";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vu", order.VendorUsername);
            cmd.Parameters.AddWithValue("@crop", order.RequestedCrop);
            cmd.Parameters.AddWithValue("@weight", order.RequestedWeight);
            cmd.Parameters.AddWithValue("@up", order.UnitPrice);
            cmd.Parameters.AddWithValue("@tot", order.TotalAmount);
            cmd.Parameters.AddWithValue("@do", order.DateOrdered);
            cmd.Parameters.AddWithValue("@eta", order.Eta);
            cmd.Parameters.AddWithValue("@os", order.OrderStatus);
            cmd.ExecuteNonQuery();

            order.DbId = (int)cmd.LastInsertedId;
            order.OrderID = $"ORD-{order.DbId}";
        }

        public static void InsertDispatchAndPayout(DispatchAllocationRecord allocation, FarmerPayoutLedger payout)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();

            int invId = ParseNumericId(allocation.InventoryId, "INV-");
            int ordId = ParseNumericId(allocation.OrderId, "ORD-");

            // 1. Mark order as Allocated only if still Pending (prevents duplicate dispatch)
            using (var cmdOrd = new MySqlCommand(
                "UPDATE orders SET order_status = 'Allocated' WHERE order_id = @oid AND order_status = 'Pending'", conn, tx))
            {
                cmdOrd.Parameters.AddWithValue("@oid", ordId);
                int affected = cmdOrd.ExecuteNonQuery();
                if (affected == 0)
                {
                    throw new InvalidOperationException($"Order {allocation.OrderId} has already been allocated or is no longer pending.");
                }
            }

            // 2. Deduct stock from inventory
            using (var cmdStock = new MySqlCommand(
                "UPDATE inventory SET weight = GREATEST(0, weight - (SELECT requested_weight FROM orders WHERE order_id = @oid)) WHERE inventory_id = @iid",
                conn, tx))
            {
                cmdStock.Parameters.AddWithValue("@oid", ordId);
                cmdStock.Parameters.AddWithValue("@iid", invId);
                cmdStock.ExecuteNonQuery();
            }

            // 3. Insert order_details (Allocation)
            const string insDet = @"
                INSERT INTO order_details (inventory_id, order_id, admin_id, dispatched_at, ETA_delivery, order_status)
                VALUES (
                    @iid,
                    @oid,
                    (SELECT admin_id FROM admin WHERE username = @au LIMIT 1),
                    @da,
                    '09:00:00',
                    'Allocated'
                )";
            int detailId;
            using (var cmdDet = new MySqlCommand(insDet, conn, tx))
            {
                cmdDet.Parameters.AddWithValue("@iid", invId);
                cmdDet.Parameters.AddWithValue("@oid", ordId);
                cmdDet.Parameters.AddWithValue("@au", allocation.AdminUsername);
                cmdDet.Parameters.AddWithValue("@da", allocation.DispatchedAt);
                cmdDet.ExecuteNonQuery();
                detailId = (int)cmdDet.LastInsertedId;
                allocation.DbId = detailId;
                allocation.AllocationId = $"ALC-{detailId:D3}";
            }

            // 4. Insert Farmer Payout into payment table
            const string insPay = @"
                INSERT INTO payment (detail_id, farmer_id, vendor_id, admin_id, payment_status, total_amount)
                VALUES (
                    @did,
                    (SELECT farmer_id FROM inventory WHERE inventory_id = @iid LIMIT 1),
                    (SELECT vendor_id FROM orders WHERE order_id = @oid LIMIT 1),
                    (SELECT admin_id FROM admin WHERE username = @au LIMIT 1),
                    'Pending',
                    @amt
                )";

            using (var cmdPay = new MySqlCommand(insPay, conn, tx))
            {
                cmdPay.Parameters.AddWithValue("@did", detailId);
                cmdPay.Parameters.AddWithValue("@iid", invId);
                cmdPay.Parameters.AddWithValue("@oid", ordId);
                cmdPay.Parameters.AddWithValue("@au", payout.PayerUsername);
                cmdPay.Parameters.AddWithValue("@amt", payout.TotalAmount);
                cmdPay.ExecuteNonQuery();
                payout.DbId = (int)cmdPay.LastInsertedId;
                payout.PayoutId = $"PAY-{payout.DbId}";
                payout.AllocationId = allocation.AllocationId;
            }

            tx.Commit();
        }

        public static void ReleaseFarmerPayout(FarmerPayoutLedger payout)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();

            int payId = ParseNumericId(payout.PayoutId, "PAY-");

            using (var cmd1 = new MySqlCommand(
                "UPDATE payment SET payment_status = 'Paid' WHERE payment_id = @pid", conn, tx))
            {
                cmd1.Parameters.AddWithValue("@pid", payId);
                cmd1.ExecuteNonQuery();
            }

            using (var cmd2 = new MySqlCommand(
                "UPDATE farmer SET credit_balance = credit_balance + @amt WHERE username = @fu", conn, tx))
            {
                cmd2.Parameters.AddWithValue("@amt", payout.TotalAmount);
                cmd2.Parameters.AddWithValue("@fu", payout.FarmerUsername);
                cmd2.ExecuteNonQuery();
            }

            payout.PaymentStatus = "Paid";
            tx.Commit();
        }

        // =====================================================================
        // QCI & SRP LOOKUP HELPERS
        // =====================================================================
        public static QCInspectionRecord? GetLatestQCI(string batchId)
        {
            return QCIHistory
                .Where(q => q.InventoryId.Equals(batchId, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(q => q.InspectedAt)
                .FirstOrDefault();
        }

        public static string GetBatchQciStatus(string batchId)
        {
            var batch = Inventory.FirstOrDefault(b => b.BatchID.Equals(batchId, StringComparison.OrdinalIgnoreCase));
            if (batch != null && batch.IsCancelled) return "Rejected";

            var qci = GetLatestQCI(batchId);
            return qci?.Status ?? "Pending";
        }

        public static string GetBatchGrade(string batchId)
        {
            var qci = GetLatestQCI(batchId);
            return qci?.AssignedGrade ?? "Pending QCI";
        }

        public static decimal GetBatchSRP(string batchId)
        {
            var qci = GetLatestQCI(batchId);
            if (qci == null || qci.Status != "Approved") return 0m;
            return qci.SuggestedRetailPrice;
        }

        public static string EvaluateQualityGrade(
            int visualScore,
            string firmnessCheck,
            decimal defectPercent,
            out string evaluationBasis)
        {
            var notes = new List<string>();

            if (visualScore < 60)
            {
                evaluationBasis = $"Visual score ({visualScore}) below 60";
                return "Rejected";
            }

            if (defectPercent > 25.0m)
            {
                evaluationBasis = $"Severe defect/spoilage ({defectPercent:N1}% > 25%)";
                return "Rejected";
            }

            if (firmnessCheck.Equals("Soft/Wilted", StringComparison.OrdinalIgnoreCase) &&
                (defectPercent > 10.0m || visualScore < 75))
            {
                evaluationBasis = $"Soft/Wilted with {defectPercent:N1}% defects & {visualScore} visual score";
                return "Rejected";
            }

            int gradeTier = visualScore >= 90 ? 1 : visualScore >= 75 ? 2 : 3;
            notes.Add($"Visual: {visualScore}/100");

            if (firmnessCheck.Equals("Slightly Soft", StringComparison.OrdinalIgnoreCase))
            {
                if (gradeTier < 2) gradeTier = 2;
                notes.Add("Slightly Soft (Grade A blocked)");
            }
            else if (firmnessCheck.Equals("Soft/Wilted", StringComparison.OrdinalIgnoreCase))
            {
                if (gradeTier < 3) gradeTier = 3;
                notes.Add("Soft/Wilted (capped at Grade C)");
            }
            else
            {
                notes.Add("Firm");
            }

            if (defectPercent > 10.0m)
            {
                if (gradeTier < 3) gradeTier = 3;
                notes.Add($"Defects {defectPercent:N1}% (>10% grade drop)");
            }
            else if (defectPercent > 5.0m)
            {
                if (gradeTier < 2) gradeTier = 2;
                notes.Add($"Defects {defectPercent:N1}% (Grade A blocked)");
            }
            else
            {
                notes.Add($"Defects {defectPercent:N1}%");
            }

            evaluationBasis = string.Join(" | ", notes);
            return gradeTier switch
            {
                1 => "Grade A",
                2 => "Grade B",
                _ => "Grade C"
            };
        }

        public static decimal ComputeSRPByGrade(string category, string grade)
        {
            decimal baseGradeAPrice = category switch
            {
                "Perishables" => 60.00m,
                "Root Crops" => 50.00m,
                "Grains" => 90.00m,
                _ => 55.00m
            };

            return grade switch
            {
                "Grade A" => baseGradeAPrice,
                "Grade B" => Math.Round(baseGradeAPrice * 0.85m, 2),
                "Grade C" => Math.Round(baseGradeAPrice * 0.70m, 2),
                _ => 0m
            };
        }

        // =====================================================================
        // AUTHENTICATION HELPERS
        // =====================================================================
        public static IEnumerable<UserAccount> GetUsersByRole(UserRole role)
        {
            return role switch
            {
                UserRole.Farmer => Farmers,
                UserRole.Vendor => Vendors,
                UserRole.Admin => Admins,
                _ => Enumerable.Empty<UserAccount>()
            };
        }

        public static bool IsUsernameTaken(string username)
        {
            string trimmed = username.Trim();
            using var conn = OpenConnection();
            const string sql = @"
                SELECT COUNT(*) FROM (
                    SELECT username FROM farmer WHERE username = @u
                    UNION ALL
                    SELECT username FROM vendor WHERE username = @u
                    UNION ALL
                    SELECT username FROM admin WHERE username = @u
                ) t";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", trimmed);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public static bool IsContactNoTaken(string contactNo, UserRole? excludeRole = null, int excludeDbId = 0)
        {
            string trimmed = contactNo.Trim();
            using var conn = OpenConnection();
            const string sql = @"
                SELECT COUNT(*) FROM (
                    SELECT contact_no FROM farmer WHERE contact_no = @c AND NOT (@role = 'Farmer' AND farmer_id = @id)
                    UNION ALL
                    SELECT contact_no FROM vendor WHERE contact_no = @c AND NOT (@role = 'Vendor' AND vendor_id = @id)
                    UNION ALL
                    SELECT contact_no FROM admin  WHERE contact_no = @c AND NOT (@role = 'Admin'  AND admin_id  = @id)
                ) t";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", trimmed);
            cmd.Parameters.AddWithValue("@role", excludeRole?.ToString() ?? string.Empty);
            cmd.Parameters.AddWithValue("@id", excludeDbId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public static bool IsEmailTaken(string email, UserRole? excludeRole = null, int excludeDbId = 0)
        {
            string trimmed = email.Trim();
            using var conn = OpenConnection();
            const string sql = @"
                SELECT COUNT(*) FROM (
                    SELECT email FROM farmer WHERE LOWER(email) = LOWER(@e) AND NOT (@role = 'Farmer' AND farmer_id = @id)
                    UNION ALL
                    SELECT email FROM vendor WHERE LOWER(email) = LOWER(@e) AND NOT (@role = 'Vendor' AND vendor_id = @id)
                    UNION ALL
                    SELECT email FROM admin  WHERE LOWER(email) = LOWER(@e) AND NOT (@role = 'Admin'  AND admin_id  = @id)
                ) t";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@e", trimmed);
            cmd.Parameters.AddWithValue("@role", excludeRole?.ToString() ?? string.Empty);
            cmd.Parameters.AddWithValue("@id", excludeDbId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public static UserAccount? Authenticate(string username, string password, UserRole role)

        {

            string trimmed = username.Trim();

            UserAccount? candidate = FindUserRecordByUsernameAndRole(trimmed, role);

            if (candidate == null) return null;



            bool passwordMatches = candidate.Password == password ||

            (!string.IsNullOrWhiteSpace(candidate.BackupPassword) && candidate.BackupPassword == password);



            return passwordMatches ? candidate : null;

        }



        private static UserAccount? FindUserRecordByUsernameAndRole(string username, UserRole role)

        {

            using var conn = OpenConnection();



            if (role == UserRole.Farmer)

            {

                using var cmd = new MySqlCommand(

                "SELECT farmer_id, username, name, email, password, backup_password, contact_no, farm_name, location, years_farming, credit_balance, must_change_password, is_active, last_online FROM farmer WHERE LOWER(username) = LOWER(@u) LIMIT 1",

                conn);

                cmd.Parameters.AddWithValue("@u", username);

                using var r = cmd.ExecuteReader();

                if (!r.Read()) return null;



                return new Farmer

                {

                    DbId = r.GetInt32("farmer_id"),

                    Username = r.GetString("username"),

                    Name = r.GetString("name"),

                    Email = r.GetString("email"),

                    Password = r.GetString("password"),

                    BackupPassword = r.GetString("backup_password"),

                    ContactNo = r.GetString("contact_no"),

                    FarmName = r.GetString("farm_name"),

                    Address = r.GetString("location"),

                    YearsOfBeingAFarmer = r.GetInt32("years_farming"),

                    CreditBalance = r.GetDecimal("credit_balance"),

                    MustChangePassword = r.GetBoolean("must_change_password"),

                    IsActiveMember = r.GetBoolean("is_active"),

                    LastLoginDate = r.GetDateTime("last_online")

                };

            }



            if (role == UserRole.Vendor)

            {

                using var cmd = new MySqlCommand(

                "SELECT vendor_id, username, name, email, password, backup_password, contact_no, market_location, stall_name, must_change_password, is_active, last_online FROM vendor WHERE LOWER(username) = LOWER(@u) LIMIT 1",

                conn);

                cmd.Parameters.AddWithValue("@u", username);

                using var r = cmd.ExecuteReader();

                if (!r.Read()) return null;



                string loc = r.GetString("market_location");

                return new Vendor

                {

                    DbId = r.GetInt32("vendor_id"),

                    Username = r.GetString("username"),

                    Name = r.GetString("name"),

                    Email = r.GetString("email"),

                    Password = r.GetString("password"),

                    BackupPassword = r.GetString("backup_password"),

                    ContactNo = r.GetString("contact_no"),

                    MarketLocation = loc,

                    Address = loc,

                    StallName = r.GetString("stall_name"),

                    MustChangePassword = r.GetBoolean("must_change_password"),

                    IsActiveMember = r.GetBoolean("is_active"),

                    LastLoginDate = r.GetDateTime("last_online")

                };

            }



            using (var cmd = new MySqlCommand(

            "SELECT admin_id, username, name, email, password, backup_password, contact_no, address, department, must_change_password, is_active, last_online FROM admin WHERE LOWER(username) = LOWER(@u) LIMIT 1",

            conn))

            {

                cmd.Parameters.AddWithValue("@u", username);

                using var r = cmd.ExecuteReader();

                if (!r.Read()) return null;



                return new Admin

                {

                    DbId = r.GetInt32("admin_id"),

                    Username = r.GetString("username"),

                    Name = r.GetString("name"),

                    Email = r.GetString("email"),

                    Password = r.GetString("password"),

                    BackupPassword = r.GetString("backup_password"),

                    ContactNo = r.GetString("contact_no"),

                    Address = r.GetString("address"),

                    Department = r.GetString("department"),

                    MustChangePassword = r.GetBoolean("must_change_password"),

                    IsActiveMember = r.GetBoolean("is_active"),

                    LastLoginDate = r.GetDateTime("last_online")

                };

            }

        }

        public static UserAccount? FindByUsernameAndRole(string username, UserRole role)
        {
            string trimmed = username.Trim();
            return GetUsersByRole(role).FirstOrDefault(u =>
                u.Username.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        public static string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var random = new Random();
            char[] buffer = new char[8];
            for (int i = 0; i < buffer.Length; i++)
                buffer[i] = chars[random.Next(chars.Length)];
            return $"Temp_{new string(buffer)}";
        }

        public static string GenerateBackupPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();
            char[] buffer = new char[8];
            for (int i = 0; i < buffer.Length; i++)
                buffer[i] = chars[random.Next(chars.Length)];
            return $"BK-{new string(buffer)}";
        }

        public static ProduceBatch CreateBatch(string farmerUsername, string farmerName, string category, string variety,
            decimal weightKg, DateTime? harvestDate = null)
        {
            DateTime hDate = harvestDate ?? DateTime.Now;
            return category switch
            {
                "Root Crops" => new RootCrop(string.Empty, farmerUsername, farmerName, variety, weightKg, hDate, true),
                "Grains" => new GrainCrop(string.Empty, farmerUsername, farmerName, variety, weightKg, hDate, 12.0m),
                _ => new PerishableCrop(string.Empty, farmerUsername, farmerName, variety, weightKg, hDate, 6)
            };
        }
    }
}