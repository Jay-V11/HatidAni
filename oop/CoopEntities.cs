// ================= FILE: CoopEntities.cs =================
using System;

namespace WinFormsApp1
{
    public enum UserRole
    {
        Farmer,
        Vendor,
        Admin
    }

    // =========================================================================
    // ENTITY BASE: UserAccount (Abstract)
    // =========================================================================
    // ================= IN FILE: CoopEntities.cs =================
    public abstract class UserAccount
    {
        public string Username { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string BackupPassword { get; set; } = string.Empty;
        public bool MustChangePassword { get; set; }
        public DateTime LastLoginDate { get; set; } = DateTime.Now;
        public bool IsActiveMember { get; set; } = true;

        public abstract UserRole Role { get; }

        public void RecordLogin()
        {
            LastLoginDate = DateTime.Now;
            IsActiveMember = true;
        }

        public bool CheckInactivity(int maxInactiveDays = 90)
        {
            if ((DateTime.Now - LastLoginDate).TotalDays > maxInactiveDays)
            {
                IsActiveMember = false;
            }
            return IsActiveMember;
        }
    }

    public class Farmer : UserAccount
    {
        public override UserRole Role => UserRole.Farmer;
        public string FarmName { get; set; } = string.Empty;
        public int YearsOfBeingAFarmer { get; set; } = 1;
        public decimal CreditBalance { get; private set; }

        public void AddPayoutCredit(decimal amount)
        {
            if (amount > 0) CreditBalance += amount;
        }
    }

    public class Vendor : UserAccount
    {
        public override UserRole Role => UserRole.Vendor;
        public string StallName { get; set; } = string.Empty;
        public string MarketLocation { get; set; } = string.Empty;
    }

    public class Admin : UserAccount
    {
        public override UserRole Role => UserRole.Admin;
        public string Department { get; set; } = "Operations";
    }

    // =========================================================================
    // ENTITY BASE: ProduceBatch (Abstract + 3-Crop Hierarchy)
    // Note: QciStatus and Price are NOT stored here; they come from QCI.
    // =========================================================================
    public abstract class ProduceBatch
    {
        public string BatchID { get; set; }
        public string FarmerUsername { get; set; }
        public string FarmerName { get; set; }
        public string Category { get; set; }
        public string Variety { get; set; }
        public decimal WeightKg { get; set; }
        public DateTime HarvestDate { get; set; }
        public bool IsCancelled { get; set; }
        public string CancellationReason { get; set; } = string.Empty;

        protected ProduceBatch(string batchId, string farmerUsername, string farmerName, string category,
            string variety, decimal weightKg, DateTime harvestDate)
        {
            BatchID = batchId;
            FarmerUsername = farmerUsername;
            FarmerName = farmerName;
            Category = category;
            Variety = variety;
            WeightKg = weightKg;
            HarvestDate = harvestDate;
        }

        public abstract int ShelfLifeDays { get; }

        public DateTime ExpiryDate => HarvestDate.AddDays(ShelfLifeDays);

        public int GetRemainingDays()
        {
            int days = (int)Math.Ceiling((ExpiryDate - DateTime.Now).TotalDays);
            return Math.Max(0, days);
        }

        public void CancelBatch(string reason)
        {
            IsCancelled = true;
            CancellationReason = string.IsNullOrWhiteSpace(reason) ? "No reason specified." : reason.Trim();
        }
    }

    public class PerishableCrop : ProduceBatch
    {
        private readonly int _shelfLifeDays;

        public PerishableCrop(string batchId, string farmerUsername, string farmerName,
            string variety, decimal weightKg, DateTime harvestDate, int shelfLifeDays = 6)
            : base(batchId, farmerUsername, farmerName, "Perishables", variety, weightKg, harvestDate)
        {
            _shelfLifeDays = Math.Max(1, shelfLifeDays);
        }

        public override int ShelfLifeDays => _shelfLifeDays;
    }

    public class RootCrop : ProduceBatch
    {
        public bool IsCured { get; set; }

        public RootCrop(string batchId, string farmerUsername, string farmerName,
            string variety, decimal weightKg, DateTime harvestDate, bool isCured = true)
            : base(batchId, farmerUsername, farmerName, "Root Crops", variety, weightKg, harvestDate)
        {
            IsCured = isCured;
        }

        public override int ShelfLifeDays => IsCured ? 30 : 14;
    }

    public class GrainCrop : ProduceBatch
    {
        public decimal MoisturePercent { get; set; }

        public GrainCrop(string batchId, string farmerUsername, string farmerName,
            string variety, decimal weightKg, DateTime harvestDate, decimal moisturePercent = 12.0m)
            : base(batchId, farmerUsername, farmerName, "Grains", variety, weightKg, harvestDate)
        {
            MoisturePercent = moisturePercent;
        }

        public override int ShelfLifeDays => MoisturePercent <= 14.0m ? 180 : 60;
    }

    // =========================================================================
    // TRANSACTION, QCI & LEDGER ENTITIES
    // =========================================================================
    public class VendorPreOrder
    {
        public string OrderID { get; set; } = string.Empty;
        public string VendorUsername { get; set; } = string.Empty;
        public string StallName { get; set; } = string.Empty;
        public string RequestedCrop { get; set; } = string.Empty;
        public decimal RequestedWeight { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentTerm { get; set; } = "COD";
        public DateTime DateOrdered { get; set; } = DateTime.Now;
        public DateTime Eta { get; set; } = DateTime.Now.AddDays(1);
        public string OrderStatus { get; set; } = "Pending";
        public string PaymentStatus { get; set; } = "COD - On Delivery";
        public string AllocationId { get; set; } = string.Empty;
        public string CancellationReason { get; set; } = string.Empty;

        public void CancelOrder(string reason = "Cancelled due to account inactivity.")
        {
            OrderStatus = "Cancelled";
            CancellationReason = reason;
        }
    }

    // ================= IN FILE: CoopEntities.cs =================
    public class QCInspectionRecord
    {
        public string InspectionId { get; set; } = string.Empty;
        public string InventoryId { get; set; } = string.Empty;
        public string AdminUsername { get; set; } = string.Empty;
        public int VisualScore { get; set; }
        public string FirmnessCheck { get; set; } = "Firm";
        public decimal DefectSpoilagePercent { get; set; } = 0m;
        public string Status { get; set; } = "Approved"; // Approved or Rejected
        public string AssignedGrade { get; set; } = string.Empty; // Grade A, Grade B, Grade C, Rejected
        public decimal SuggestedRetailPrice { get; set; }
        public string RejectionReason { get; set; } = string.Empty;
        public DateTime InspectedAt { get; set; } = DateTime.Now;
    }

    // Weight removed from Dispatch record (Revision #27)
    public class DispatchAllocationRecord
    {
        public string AllocationId { get; set; } = string.Empty;
        public string InventoryId { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string AdminUsername { get; set; } = string.Empty;
        public DateTime DispatchedAt { get; set; } = DateTime.Now;
    }

    public class FarmerPayoutLedger
    {
        public string PayoutId { get; set; } = string.Empty;
        public string AllocationId { get; set; } = string.Empty;
        public string FarmerUsername { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public string PayerUsername { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
    }
}