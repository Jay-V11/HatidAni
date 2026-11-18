using System;
using System.Linq;

namespace WinFormsApp1
{
    // =========================================================================
    // 1. STAKEHOLDER HIERARCHY (Abstraction, Inheritance, Encapsulation)
    // =========================================================================
    public abstract class UserAccount
    {
        public string UserID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; } = "member@hatidani.ph";
        public string Password { get; set; }
        public string BackupPassword { get; set; }

        private bool _isActiveMember = true;
        // ENCAPSULATION: Publicly read-only; can ONLY be modified by an Admin instance
        public bool IsActiveMember => _isActiveMember;

        internal void SetActiveStatus(Admin authorizedAdmin, bool isActive)
        {
            if (authorizedAdmin == null)
                throw new UnauthorizedAccessException("Only an authorized Admin can modify member active status.");
            _isActiveMember = isActive;
        }

        private string _contactNo;
        public string ContactNo
        {
            get => _contactNo;
            set
            {
                string digitsOnly = new string((value ?? "").Where(char.IsDigit).ToArray());
                if (string.IsNullOrEmpty(digitsOnly))
                    throw new ArgumentException("Contact number must contain digits only.");
                _contactNo = digitsOnly;
            }
        }

        public string Contact
        {
            get => ContactNo;
            set => ContactNo = value;
        }

        public abstract string GetRoleTitle();
    }

    public class Farmer : UserAccount
    {
        public string FarmerId => UserID;
        public string FarmName { get; set; } = "Partner Family Farm";
        public int YearsOfBeingAFarmer { get; set; } = 5;

        public override string GetRoleTitle() => "Farmer";

        public string GetFarmerDetails()
        {
            return $"Location: {Address} | Contact: {ContactNo} | Experience: {YearsOfBeingAFarmer} yrs";
        }
    }

    public class Vendor : UserAccount
    {
        public string VendorId => UserID;
        public string StallName { get; set; } = "Public Market Stall";
        public string MarketLocation { get; set; } = "Quezon City Central Market";

        private decimal _creditBalanceLista = 5450.00m;
        public decimal CreditBalanceLista
        {
            get => _creditBalanceLista;
            private set => _creditBalanceLista = value < 0 ? 0 : value;
        }

        public override string GetRoleTitle() => "Vendor";

        public bool UpdateCreditBalance(decimal amountDelta)
        {
            if (_creditBalanceLista + amountDelta < 0)
                return false;

            CreditBalanceLista += amountDelta;
            return true;
        }
    }

    public class Admin : UserAccount
    {
        public string AdminId => UserID;
        public string Department { get; set; } = "System Operations & Logistics";

        public override string GetRoleTitle() => "Admin";

        // EXCLUSIVE ADMIN CAPABILITY: Manage member active/inactive status
        public void ManageMemberStatus(UserAccount member, bool isActive)
        {
            if (member == null)
                throw new ArgumentNullException(nameof(member), "No member selected.");

            if (member is Admin)
                throw new InvalidOperationException("Admin accounts cannot be deactivated from the member directory.");

            member.SetActiveStatus(this, isActive);
        }
    }

    // =========================================================================
    // 2. PRODUCE BATCH HIERARCHY (Abstraction, Inheritance & Polymorphism)
    // =========================================================================
    public abstract class ProduceBatch
    {
        protected string batchID;
        protected string farmerId;
        protected string cropType;
        protected decimal weightKg;
        protected DateTime harvestTime;
        protected string qciStatus;
        protected string qualityGrade;

        public string BatchID { get => batchID; set => batchID = value; }
        public string FarmerId { get => farmerId; set => farmerId = value; }
        public string FarmerName { get; set; }
        public string Category { get; set; }
        public string CropType { get => cropType; set => cropType = value; }
        public decimal PricePerKg { get; set; }

        public decimal WeightKg
        {
            get => weightKg;
            set => weightKg = value >= 0 ? value : throw new ArgumentException("Weight cannot be negative.");
        }

        public DateTime HarvestTime { get => harvestTime; set => harvestTime = value; }
        public string QciStatus { get => qciStatus; set => qciStatus = value; }
        public string QualityGrade { get => qualityGrade; set => qualityGrade = value; }

        protected ProduceBatch(string batchId, string farmerId, string farmerName, string category, string cropType, decimal weightKg, decimal pricePerKg, DateTime harvestTime)
        {
            this.batchID = batchId;
            this.farmerId = farmerId;
            this.FarmerName = farmerName;
            this.Category = category;
            this.cropType = cropType;
            this.WeightKg = weightKg;
            this.PricePerKg = pricePerKg;
            this.harvestTime = harvestTime;
            this.qciStatus = "Pending";
            this.qualityGrade = "Unassigned";
        }

        public abstract int GetRemainingDays();
    }

    public class PerishableVegetable : ProduceBatch
    {
        public double StorageTempC { get; set; }

        public PerishableVegetable(string batchId, string farmerId, string farmerName, string category, string cropType, decimal weightKg, decimal pricePerKg, DateTime harvestTime, double storageTempC = 8.0)
            : base(batchId, farmerId, farmerName, category, cropType, weightKg, pricePerKg, harvestTime)
        {
            StorageTempC = storageTempC;
        }

        public override int GetRemainingDays()
        {
            int maxDays = StorageTempC <= 8.0 ? 7 : 3;
            int elapsed = Math.Max(0, (DateTime.Now - HarvestTime).Days);
            return Math.Max(0, maxDays - elapsed);
        }
    }

    public class RootCrop : ProduceBatch
    {
        public bool IsCured { get; set; }

        public RootCrop(string batchId, string farmerId, string farmerName, string category, string cropType, decimal weightKg, decimal pricePerKg, DateTime harvestTime, bool isCured = true)
            : base(batchId, farmerId, farmerName, category, cropType, weightKg, pricePerKg, harvestTime)
        {
            IsCured = isCured;
        }

        public override int GetRemainingDays()
        {
            int maxDays = IsCured ? 30 : 12;
            int elapsed = Math.Max(0, (DateTime.Now - HarvestTime).Days);
            return Math.Max(0, maxDays - elapsed);
        }
    }

    // =========================================================================
    // 3. TRANSACTIONAL ENTITIES
    // =========================================================================
    public class VendorPreOrder
    {
        public string OrderID { get; set; }
        public string VendorId { get; set; }
        public string StallName { get; set; }
        public string RequestedCrop { get; set; }
        public decimal RequestedWeight { get; set; }
        public string PaymentTerm { get; set; }
        public string OrderStatus { get; set; } = "Pending";

        public void CancelOrder()
        {
            if (OrderStatus != "Fulfilled")
                OrderStatus = "Cancelled";
        }
    }

    public class QCInspectionRecord
    {
        public string InspectionId { get; set; }
        public string InventoryId { get; set; }
        public string AdminId { get; set; }
        public int VisualScore { get; set; }
        public string AssignedGrade { get; set; }
    }

    public class DispatchAllocationRecord
    {
        public string AllocationId { get; set; }
        public string InventoryId { get; set; }
        public string OrderId { get; set; }
        public string AdminId { get; set; }
        public decimal AllocatedWeightKg { get; set; }
    }

    public class FarmerPayoutLedger
    {
        public string PayoutId { get; set; }
        public string FarmerId { get; set; }
        public string FarmerName { get; set; }
        public string PayerUserId { get; set; }
        public string OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
    }
}