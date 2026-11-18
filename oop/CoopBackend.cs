using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // =========================================================================
    // 1. BOUNDARY BASE CLASS (UML <<abstract>> BaseTransactionForm)
    // =========================================================================
    public class BaseTransactionForm : Form
    {
        public virtual void ProcessSubmit()
        {
        }
    }

    // =========================================================================
    // 2. DATA ACCESS LAYER (UML <<control>> CoopRepository)
    // =========================================================================
    public class CoopRepository
    {
        private string connectionString = "Server=localhost;Database=PROJECT;Uid=root;Pwd=;";
        private string connectionState = "InMemoryMockActive";

        public string ConnectionState => connectionState;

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

        public void UpdateCredit(string vendorId, decimal amountDelta)
        {
            var vendor = AppDatabase.Vendors.OfType<Vendor>()
                .FirstOrDefault(v => v.VendorId.Equals(vendorId, StringComparison.OrdinalIgnoreCase));

            vendor?.UpdateCreditBalance(amountDelta);
        }

        // PURGE RULE: Removes all inactive members and cleans up pending dependent records
        public int RemoveInactiveMembers()
        {
            var inactiveFarmerIds = AppDatabase.Farmers
                .Where(f => !f.IsActiveMember)
                .Select(f => f.UserID)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var inactiveVendorIds = AppDatabase.Vendors
                .Where(v => !v.IsActiveMember)
                .Select(v => v.UserID)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            int removedCount = AppDatabase.Farmers.RemoveAll(f => !f.IsActiveMember)
                             + AppDatabase.Vendors.RemoveAll(v => !v.IsActiveMember);

            if (inactiveFarmerIds.Count > 0)
            {
                AppDatabase.Inventory.RemoveAll(b =>
                    inactiveFarmerIds.Contains(b.FarmerId) && b.QciStatus == "Pending");
            }

            if (inactiveVendorIds.Count > 0)
            {
                foreach (var order in AppDatabase.VendorOrders.Where(o =>
                    inactiveVendorIds.Contains(o.VendorId) && o.OrderStatus == "Pending"))
                {
                    order.CancelOrder();
                }
            }

            if (AppDatabase.CurrentUser != null && !AppDatabase.CurrentUser.IsActiveMember)
            {
                AppDatabase.CurrentUser = null;
            }

            return removedCount;
        }
    }

    // =========================================================================
    // 3. CONTROL LAYER (UML <<control>> QCIController & DispatchMatching)
    // =========================================================================
    public class QCIController
    {
        private readonly CoopRepository _repository;

        public QCIController(CoopRepository repository)
        {
            _repository = repository;
        }

        public QCInspectionRecord ProcessInspection(ProduceBatch batch, string adminId, int visualScore, string selectedGrade, bool isApproved)
        {
            string finalGrade = isApproved ? selectedGrade : "Rejected";
            batch.QciStatus = isApproved ? "Approved" : "Rejected";
            batch.QualityGrade = finalGrade;

            _repository.SaveProduceBatch(batch);

            var record = new QCInspectionRecord
            {
                InspectionId = $"QCI-{(AppDatabase.QCIHistory.Count + 1):D3}",
                InventoryId = batch.BatchID,
                AdminId = adminId,
                VisualScore = visualScore,
                AssignedGrade = finalGrade
            };

            AppDatabase.QCIHistory.Add(record);
            return record;
        }
    }

    public class DispatchMatching
    {
        private readonly CoopRepository _repository;

        private string allocationId;
        private decimal allocatedWeight;
        private string tradeTier;
        private decimal daPriceBenchmark;

        public string AllocationId => allocationId;
        public decimal AllocatedWeight => allocatedWeight;
        public string TradeTier => tradeTier;
        public decimal DaPriceBenchmark => daPriceBenchmark;

        public DispatchMatching(CoopRepository repository)
        {
            _repository = repository;
        }

        public bool ValidatePrice(decimal unitPrice, string qualityGrade)
        {
            if (qualityGrade == "Rejected") return false;
            return unitPrice > 0;
        }

        public void CalcMetrics(decimal weightKg, decimal basePricePerKg, string qualityGrade)
        {
            allocatedWeight = weightKg;
            decimal multiplier = qualityGrade == "Grade A" ? 1.10m :
                                 qualityGrade == "Grade B" ? 1.00m : 0.85m;

            daPriceBenchmark = Math.Round(basePricePerKg * multiplier, 2);
            tradeTier = weightKg >= 100m ? "Wholesale Tier A" : "Retail Tier B";
        }

        public bool ProcessDispatch(ProduceBatch batch, VendorPreOrder order, string adminId, decimal requestedAllocateKg)
        {
            if (batch == null || order == null)
                throw new ArgumentException("Both a Vendor Preorder and an Approved Batch must be selected.");

            if (batch.QciStatus != "Approved")
                throw new InvalidOperationException("Only QCI-Approved batches can be dispatched.");

            if (requestedAllocateKg <= 0 || requestedAllocateKg > batch.WeightKg)
                throw new InvalidOperationException($"Cannot allocate {requestedAllocateKg} kg. Available stock: {batch.WeightKg} kg.");

            if (batch.GetRemainingDays() <= 0)
                throw new InvalidOperationException($"Batch {batch.BatchID} has expired (0 remaining shelf-life days).");

            if (!ValidatePrice(batch.PricePerKg, batch.QualityGrade))
                throw new InvalidOperationException("Batch failed price/grade validation.");

            CalcMetrics(requestedAllocateKg, batch.PricePerKg, batch.QualityGrade);

            batch.WeightKg -= allocatedWeight;
            order.OrderStatus = "Allocated";

            allocationId = $"ALC-{(AppDatabase.DispatchHistory.Count + 1):D3}";
            var allocation = new DispatchAllocationRecord
            {
                AllocationId = allocationId,
                InventoryId = batch.BatchID,
                OrderId = order.OrderID,
                AdminId = adminId,
                AllocatedWeightKg = allocatedWeight
            };

            decimal totalPayout = Math.Round(allocatedWeight * daPriceBenchmark, 2);
            var payout = new FarmerPayoutLedger
            {
                PayoutId = $"PAY-{(901 + AppDatabase.PayoutLedgers.Count)}",
                FarmerId = batch.FarmerId,
                FarmerName = batch.FarmerName,
                PayerUserId = adminId,
                OrderId = order.OrderID,
                TotalAmount = totalPayout,
                PaymentStatus = "Pending"
            };

            return _repository.SaveAllocations(allocation, payout);
        }
    }

    // =========================================================================
    // 4. CENTRAL IN-MEMORY DATABASE & SESSION STORE
    // =========================================================================
    public static class AppDatabase
    {
        public static UserAccount CurrentUser { get; set; }

        public static List<UserAccount> Farmers = new List<UserAccount>
        {
            new Farmer
            {
                UserID = "F-1001",
                Name = "Jobert Austria",
                FarmName = "Austria Family Farm",
                Address = "14 Santiago St. Valenzuela City",
                ContactNo = "09223513455",
                Email = "austriajobert@gmail.com",
                YearsOfBeingAFarmer = 12,
                Password = "password123",
                BackupPassword = "backup123"
            }
        };

        public static List<UserAccount> Vendors = new List<UserAccount>
        {
            new Vendor
            {
                UserID = "V-1001",
                Name = "Tobias Panget",
                StallName = "Toby's Fresh Produce Stall",
                MarketLocation = "Quezon City Central Market",
                Address = "Unit 3, 123 Kalayaan Ave, Quezon City",
                ContactNo = "09175550101",
                Email = "tobias.panget@gmail.com",
                Password = "password123",
                BackupPassword = "backup123"
            }
        };

        public static List<UserAccount> Admins = new List<UserAccount>
        {
            new Admin
            {
                UserID = "Admin01",
                Name = "Khabib Nurmagovedov",
                Department = "System Operations & Logistics",
                Address = "14, Schlovic Dagestan",
                ContactNo = "09000000000",
                Email = "admin@hatidani.com",
                Password = "adminpassword",
                BackupPassword = "backupadmin"
            }
        };

        public static List<ProduceBatch> Inventory = new List<ProduceBatch>
        {
            new PerishableVegetable("INV-101", "F-1001", "Jobert Austria", "Leafy Greens", "Pechay Tagalog", 150m, 45.00m, DateTime.Now.AddDays(-1), 7.5)
            {
                QciStatus = "Approved",
                QualityGrade = "Grade A"
            },
            new RootCrop("INV-102", "F-1001", "Jobert Austria", "Root Crops", "Kamote (Sweet Potato)", 350m, 40.00m, DateTime.Now.AddDays(-2), true)
            {
                QciStatus = "Approved",
                QualityGrade = "Grade A"
            },
            new PerishableVegetable("INV-103", "F-1001", "Jobert Austria", "Fruit Vegetables", "Kamatis (Roma Tomato)", 210m, 75.00m, DateTime.Now, 8.5)
            {
                QciStatus = "Pending",
                QualityGrade = "Unassigned"
            }
        };

        public static List<VendorPreOrder> VendorOrders = new List<VendorPreOrder>
        {
            new VendorPreOrder
            {
                OrderID = "ORD-501",
                VendorId = "V-1001",
                StallName = "Toby's Fresh Produce Stall",
                RequestedCrop = "Pechay Tagalog",
                RequestedWeight = 50m,
                PaymentTerm = "GCash"
            }
        };

        public static List<QCInspectionRecord> QCIHistory = new List<QCInspectionRecord>
        {
            new QCInspectionRecord { InspectionId = "QCI-001", InventoryId = "INV-101", AdminId = "Admin01", VisualScore = 95, AssignedGrade = "Grade A" }
        };

        public static List<DispatchAllocationRecord> DispatchHistory = new List<DispatchAllocationRecord>();

        public static List<FarmerPayoutLedger> PayoutLedgers = new List<FarmerPayoutLedger>
        {
            new FarmerPayoutLedger
            {
                PayoutId = "PAY-901",
                FarmerId = "F-1001",
                FarmerName = "Jobert Austria",
                PayerUserId = "Admin01",
                OrderId = "ORD-501",
                TotalAmount = 2475.00m,
                PaymentStatus = "Pending"
            }
        };

        public static string GenerateNewID(string rolePrefix)
        {
            if (rolePrefix == "F")
            {
                int maxNum = Farmers
                    .Select(f => int.TryParse(f.UserID.Replace("F-", ""), out int n) ? n : 1000)
                    .DefaultIfEmpty(1000)
                    .Max();
                return $"F-{maxNum + 1}";
            }
            if (rolePrefix == "V")
            {
                int maxNum = Vendors
                    .Select(v => int.TryParse(v.UserID.Replace("V-", ""), out int n) ? n : 1000)
                    .DefaultIfEmpty(1000)
                    .Max();
                return $"V-{maxNum + 1}";
            }

            int maxAdmin = Admins
                .Select(a => int.TryParse(a.UserID.Replace("Admin", ""), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"Admin{(maxAdmin + 1):D2}";
        }

        public static ProduceBatch CreateBatch(string farmerId, string farmerName, string category, string variety, decimal weightKg, decimal pricePerKg)
        {
            int maxInv = Inventory
                .Select(b => int.TryParse(b.BatchID.Replace("INV-", ""), out int n) ? n : 100)
                .DefaultIfEmpty(100)
                .Max();

            string newId = $"INV-{maxInv + 1}";
            if (category == "Root Crops")
            {
                return new RootCrop(newId, farmerId, farmerName, category, variety, weightKg, pricePerKg, DateTime.Now, true);
            }
            return new PerishableVegetable(newId, farmerId, farmerName, category, variety, weightKg, pricePerKg, DateTime.Now, 8.0);
        }
    }
}