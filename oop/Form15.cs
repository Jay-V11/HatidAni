// ================= FILE: Form15.cs =================
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class DeliveryTrackerForm : Form
    {
        public class PurchaseHistoryRow
        {
            public string OrderId { get; set; } = string.Empty;
            public string Crop { get; set; } = string.Empty;
            public string Weight { get; set; } = string.Empty;
            public decimal TotalAmount { get; set; }
            public string LogEta { get; set; } = string.Empty;
            public string AllocationStatus { get; set; } = string.Empty;
            public string PaymentStatus { get; set; } = string.Empty;
        }

        public DeliveryTrackerForm()
        {
            InitializeComponent();
            ConfigurePurchaseHistoryGrid();
        }

        public DeliveryTrackerForm(string orderId, string customerName, string address, string contact, string paymentMethod)
            : this()
        {
            lblOrderId.Text = $"PURCHASE HISTORY & RECEIPTS — {customerName.ToUpperInvariant()}";
            PopulatePurchaseHistoryGrid();
        }

        private Vendor GetActiveVendor()
        {
            if (AppDatabase.CurrentUser is Vendor v) return v;
            var fallback = AppDatabase.Vendors.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void ConfigurePurchaseHistoryGrid()
        {
            if (dgvPurchaseHistory == null) return;

            dgvPurchaseHistory.AutoGenerateColumns = false;
            dgvPurchaseHistory.AllowUserToAddRows = false;
            dgvPurchaseHistory.AllowUserToDeleteRows = false;
            dgvPurchaseHistory.ReadOnly = true;
            dgvPurchaseHistory.MultiSelect = false;
            dgvPurchaseHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseHistory.RowHeadersVisible = false;
            dgvPurchaseHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseHistory.BackgroundColor = Color.FromArgb(248, 252, 245);
            dgvPurchaseHistory.BorderStyle = BorderStyle.FixedSingle;
            dgvPurchaseHistory.GridColor = Color.FromArgb(210, 226, 206);
            dgvPurchaseHistory.RowTemplate.Height = 40;
            dgvPurchaseHistory.ColumnHeadersHeight = 46;
            dgvPurchaseHistory.EnableHeadersVisualStyles = false;

            dgvPurchaseHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 66, 30);
            dgvPurchaseHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPurchaseHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            dgvPurchaseHistory.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            dgvPurchaseHistory.DefaultCellStyle.ForeColor = Color.FromArgb(25, 35, 22);
            dgvPurchaseHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 238, 194);
            dgvPurchaseHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 30, 18);
            dgvPurchaseHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 248, 238);

            dgvPurchaseHistory.Columns.Clear();
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOrderId",
                HeaderText = "Order ID",
                DataPropertyName = nameof(PurchaseHistoryRow.OrderId),
                FillWeight = 13
            });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCrop",
                HeaderText = "Crop",
                DataPropertyName = nameof(PurchaseHistoryRow.Crop),
                FillWeight = 22
            });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colWeight",
                HeaderText = "Weight",
                DataPropertyName = nameof(PurchaseHistoryRow.Weight),
                FillWeight = 11
            });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotalAmount",
                HeaderText = "Total Amount",
                DataPropertyName = nameof(PurchaseHistoryRow.TotalAmount),
                DefaultCellStyle = new DataGridViewCellStyle { Format = "₱#,##0.00" },
                FillWeight = 14
            });
            // Revision #25: ETA under Log
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLogEta",
                HeaderText = "Delivery Log / ETA",
                DataPropertyName = nameof(PurchaseHistoryRow.LogEta),
                FillWeight = 22
            });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAllocationStatus",
                HeaderText = "Allocation Status",
                DataPropertyName = nameof(PurchaseHistoryRow.AllocationStatus),
                FillWeight = 14
            });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPaymentStatus",
                HeaderText = "Payment Term",
                DataPropertyName = nameof(PurchaseHistoryRow.PaymentStatus),
                FillWeight = 14
            });

            dgvPurchaseHistory.CellFormatting += DgvPurchaseHistory_CellFormatting;
            PopulatePurchaseHistoryGrid();
        }

        private void PopulatePurchaseHistoryGrid()
        {
            if (dgvPurchaseHistory == null) return;
            Vendor vendor = GetActiveVendor();

            var rows = AppDatabase.VendorOrders
                .Where(o => o.VendorUsername.Equals(vendor.Username, StringComparison.OrdinalIgnoreCase))
                .Select(o => new PurchaseHistoryRow
                {
                    OrderId = o.OrderID,
                    Crop = o.RequestedCrop,
                    Weight = $"{o.RequestedWeight:N0} kg",
                    TotalAmount = o.TotalAmount,
                    LogEta = $"Ordered {o.DateOrdered:MM/dd} | ETA: {o.Eta:yyyy-MM-dd}",
                    AllocationStatus = o.OrderStatus == "Pending" ? "Pending Allocation" : o.OrderStatus,
                    PaymentStatus = "COD"
                })
                .ToList();

            dgvPurchaseHistory.DataSource = null;
            dgvPurchaseHistory.DataSource = rows;
        }

        private void DgvPurchaseHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            string valueText = e.Value.ToString() ?? string.Empty;

            if (valueText == "Allocated" || valueText == "Delivered")
            {
                e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
                e.CellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            }
            else if (valueText == "Pending Allocation" || valueText == "COD")
            {
                e.CellStyle.ForeColor = Color.FromArgb(204, 92, 0);
                e.CellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            }
        }

        private void DeliveryTrackerForm_Load(object sender, EventArgs e)
        {
            Vendor vendor = GetActiveVendor();
            lblOrderId.Text = $"PURCHASE HISTORY & RECEIPTS — {vendor.Name.ToUpperInvariant()}";
            PopulatePurchaseHistoryGrid();
        }

        private void btnNavShop_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void btnBackToCheckout_Click(object sender, EventArgs e)
        {
            CheckoutForm checkout = new CheckoutForm();
            checkout.Show();
            this.Close();
        }

        // Revision #26: Displays the official receipt reflecting the selected order
        private void btnViewOrderDetails_Click(object sender, EventArgs e)
        {
            if (dgvPurchaseHistory.CurrentRow?.DataBoundItem is not PurchaseHistoryRow record)
            {
                MessageBox.Show("Please select an order row to view its Official Receipt.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Vendor vendor = GetActiveVendor();
            MessageBox.Show(
                "========================================\n" +
                "        HATID-ANI OFFICIAL RECEIPT      \n" +
                "========================================\n" +
                $"Receipt / Order No : {record.OrderId}\n" +
                $"Vendor / Stall     : {vendor.Name} ({vendor.StallName})\n" +
                $"Delivery Address   : {vendor.MarketLocation}\n" +
                $"Item Purchased     : {record.Crop}\n" +
                $"Quantity           : {record.Weight}\n" +
                $"Total Amount Due   : ₱{record.TotalAmount:N2}\n" +
                $"Payment Term       : Cash on Delivery (COD)\n" +
                $"Delivery Log       : {record.LogEta}\n" +
                $"Dispatch Status    : {record.AllocationStatus}\n" +
                "========================================",
                "Official Receipt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}