// ================= FILE: CoopBackend.cs =================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public class BaseTransactionForm : Form
    {
        public virtual void ProcessSubmit()
        {
        }
    }

    public class CoopRepository
    {
        public bool SaveProduceBatch(ProduceBatch batch)
        {
            if (batch == null) return false;
            if (!AppDatabase.Inventory.Any(b => b.BatchID == batch.BatchID))
            {
                AppDatabase.Inventory.Add(batch);
            }
            return true;
        }

        public bool SaveVendorOrder(VendorPreOrder order)
        {
            if (order == null) return false;
            if (!AppDatabase.VendorOrders.Any(o => o.OrderID == order.OrderID))
            {
                AppDatabase.VendorOrders.Add(order);
            }
            return true;
        }

        public bool SaveAllocations(DispatchAllocationRecord allocation, FarmerPayoutLedger payout)
        {
            if (allocation == null || payout == null) return false;
            AppDatabase.DispatchHistory.Add(allocation);
            AppDatabase.PayoutLedgers.Add(payout);
            return true;
        }

        public int RemoveInactiveMembers(int maxInactiveDays = 90)
        {
            foreach (var f in AppDatabase.Farmers) f.CheckInactivity(maxInactiveDays);
            foreach (var v in AppDatabase.Vendors) v.CheckInactivity(maxInactiveDays);

            var inactiveFarmers = AppDatabase.Farmers
                .Where(f => !f.IsActiveMember)
                .Select(f => f.Username)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var inactiveVendors = AppDatabase.Vendors
                .Where(v => !v.IsActiveMember)
                .Select(v => v.Username)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            int removedCount = AppDatabase.Farmers.RemoveAll(f => !f.IsActiveMember)
                             + AppDatabase.Vendors.RemoveAll(v => !v.IsActiveMember);

            if (inactiveFarmers.Count > 0)
            {
                foreach (var batch in AppDatabase.Inventory.Where(b =>
                    inactiveFarmers.Contains(b.FarmerUsername) &&
                    AppDatabase.GetBatchQciStatus(b.BatchID) == "Pending"))
                {
                    batch.CancelBatch("Purged due to farmer account inactivity.");
                }
            }

            if (inactiveVendors.Count > 0)
            {
                foreach (var order in AppDatabase.VendorOrders.Where(o =>
                    inactiveVendors.Contains(o.VendorUsername) && o.OrderStatus == "Pending"))
                {
                    order.CancelOrder("Cancelled due to vendor account inactivity.");
                }
            }

            if (AppDatabase.CurrentUser != null && !AppDatabase.CurrentUser.IsActiveMember)
            {
                AppDatabase.CurrentUser = null;
            }

            return removedCount;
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

            _repository.SaveProduceBatch(batch);

            var record = new QCInspectionRecord
            {
                InspectionId = $"QCI-{(AppDatabase.QCIHistory.Count + 1):D3}",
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

            AppDatabase.QCIHistory.Add(record);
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

            if (order.RequestedWeight <= 0 || order.RequestedWeight > batch.WeightKg)
                throw new InvalidOperationException($"Insufficient batch stock ({batch.WeightKg} kg available for {order.RequestedWeight} kg preorder).");

            if (batch.GetRemainingDays() <= 0)
                throw new InvalidOperationException($"Batch {batch.BatchID} has expired (0 remaining shelf-life days).");

            DaPriceBenchmark = qci.SuggestedRetailPrice;
            batch.WeightKg -= order.RequestedWeight;

            AllocationId = $"ALC-{(AppDatabase.DispatchHistory.Count + 1):D3}";
            order.AllocationId = AllocationId;
            order.OrderStatus = "Allocated";

            var allocation = new DispatchAllocationRecord
            {
                AllocationId = AllocationId,
                InventoryId = batch.BatchID,
                OrderId = order.OrderID,
                AdminUsername = adminUsername,
                DispatchedAt = DateTime.Now
            };

            decimal totalPayout = Math.Round(order.RequestedWeight * DaPriceBenchmark, 2);
            var payout = new FarmerPayoutLedger
            {
                PayoutId = $"PAY-{(901 + AppDatabase.PayoutLedgers.Count)}",
                AllocationId = AllocationId,
                FarmerUsername = batch.FarmerUsername,
                FarmerName = batch.FarmerName,
                PayerUsername = adminUsername,
                OrderId = order.OrderID,
                TotalAmount = totalPayout,
                PaymentStatus = "Pending"
            };

            return _repository.SaveAllocations(allocation, payout);
        }
    }

    // =========================================================================
    // CENTRAL IN-MEMORY DATABASE
    // =========================================================================
    public static class AppDatabase
    {
        public static UserAccount? CurrentUser { get; set; }

        public static List<Farmer> Farmers { get; } = new List<Farmer>
        {
            new Farmer
            {
                Username = "farmer1",
                Name = "Jobert Austria",
                FarmName = "Austria Family Farm",
                Address = "14 Santiago St. Valenzuela City",
                ContactNo = "09223513455",
                Email = "austriajobert@gmail.com",
                YearsOfBeingAFarmer = 12,
                Password = "Password123",
                BackupPassword = "BK-FARMER1",
                LastLoginDate = DateTime.Now,
                IsActiveMember = true
            }
        };

        public static List<Vendor> Vendors { get; } = new List<Vendor>
        {
            new Vendor
            {
                Username = "vendor1",
                Name = "Tobias Panget",
                StallName = "Toby's Fresh Produce Stall",
                MarketLocation = "Quezon City Central Market",
                Address = "Unit 3, 123 Kalayaan Ave, Quezon City",
                ContactNo = "09175550101",
                Email = "tobias.panget@gmail.com",
                Password = "Password123",
                BackupPassword = "BK-VENDOR1",
                LastLoginDate = DateTime.Now,
                IsActiveMember = true
            }
        };

        public static List<Admin> Admins { get; } = new List<Admin>
        {
            new Admin
            {
                Username = "admin",
                Name = "Khabib Nurmagovedov",
                Department = "System Operations & Logistics",
                Address = "14, Schlovic Dagestan",
                ContactNo = "09000000000",
                Email = "admin@hatidani.com",
                Password = "AdminPassword123",
                BackupPassword = "BK-ADMIN01",
                LastLoginDate = DateTime.Now,
                IsActiveMember = true
            }
        };

        public static List<ProduceBatch> Inventory { get; } = new List<ProduceBatch>
        {
            new PerishableCrop("INV-101", "farmer1", "Jobert Austria", "Chinese Cabbage (Pechay)", 150m, DateTime.Now.AddDays(-1), 6),
            new RootCrop("INV-102", "farmer1", "Jobert Austria", "Sweet Potato (Kamote)", 350m, DateTime.Now.AddDays(-2), true),
            new GrainCrop("INV-103", "farmer1", "Jobert Austria", "Mung Beans (Monggo)", 210m, DateTime.Now, 12.0m)
        };

        public static List<QCInspectionRecord> QCIHistory { get; } = new List<QCInspectionRecord>
        {
            new QCInspectionRecord
            {
                InspectionId = "QCI-001",
                InventoryId = "INV-101",
                AdminUsername = "admin",
                VisualScore = 95,
                FirmnessCheck = "Firm",
                DefectSpoilagePercent = 2.0m,
                Status = "Approved",
                AssignedGrade = "Grade A",
                SuggestedRetailPrice = 60.00m,
                InspectedAt = DateTime.Now.AddDays(-1)
            },
            new QCInspectionRecord
            {
                InspectionId = "QCI-002",
                InventoryId = "INV-102",
                AdminUsername = "admin",
                VisualScore = 92,
                FirmnessCheck = "Firm",
                DefectSpoilagePercent = 3.0m,
                Status = "Approved",
                AssignedGrade = "Grade A",
                SuggestedRetailPrice = 50.00m,
                InspectedAt = DateTime.Now.AddDays(-1)
            }
        };

        public static List<VendorPreOrder> VendorOrders { get; } = new List<VendorPreOrder>
        {
            new VendorPreOrder
            {
                OrderID = "ORD-501",
                VendorUsername = "vendor1",
                StallName = "Toby's Fresh Produce Stall",
                RequestedCrop = "Chinese Cabbage (Pechay)",
                RequestedWeight = 50m,
                UnitPrice = 60.00m,
                TotalAmount = 3000.00m,
                PaymentTerm = "COD",
                DateOrdered = DateTime.Now.AddDays(-1),
                Eta = DateTime.Now.AddDays(1),
                OrderStatus = "Pending",
                PaymentStatus = "COD - On Delivery"
            }
        };

        public static List<DispatchAllocationRecord> DispatchHistory { get; } = new List<DispatchAllocationRecord>();

        public static List<FarmerPayoutLedger> PayoutLedgers { get; } = new List<FarmerPayoutLedger>();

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
        // AUTHENTICATION HELPERS (Username + Password / BackupPassword)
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
            return Farmers.Any(u => u.Username.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                || Vendors.Any(u => u.Username.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                || Admins.Any(u => u.Username.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        public static UserAccount? Authenticate(string username, string password, UserRole role)
        {
            string trimmed = username.Trim();
            return GetUsersByRole(role).FirstOrDefault(u =>
                u.Username.Equals(trimmed, StringComparison.OrdinalIgnoreCase) &&
                (u.Password == password ||
                 (!string.IsNullOrWhiteSpace(u.BackupPassword) && u.BackupPassword == password)));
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
            {
                buffer[i] = chars[random.Next(chars.Length)];
            }
            return $"Temp_{new string(buffer)}";
        }

        public static string GenerateBackupPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();
            char[] buffer = new char[8];
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = chars[random.Next(chars.Length)];
            }
            return $"BK-{new string(buffer)}";
        }

        public static ProduceBatch CreateBatch(string farmerUsername, string farmerName, string category, string variety,
            decimal weightKg, DateTime? harvestDate = null)
        {
            int maxInv = Inventory
                .Select(b => int.TryParse(b.BatchID.Replace("INV-", ""), out int n) ? n : 100)
                .DefaultIfEmpty(100)
                .Max();

            string newId = $"INV-{maxInv + 1}";
            DateTime hDate = harvestDate ?? DateTime.Now;

            return category switch
            {
                "Root Crops" => new RootCrop(newId, farmerUsername, farmerName, variety, weightKg, hDate, true),
                "Grains" => new GrainCrop(newId, farmerUsername, farmerName, variety, weightKg, hDate, 12.0m),
                _ => new PerishableCrop(newId, farmerUsername, farmerName, variety, weightKg, hDate, 6)
            };
        }
    }
}