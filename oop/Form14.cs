// ================= FILE: Form14.cs =================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class CheckoutForm : Form
    {
        private readonly List<ShopForm.CropItem> _cartItems;
        private readonly CoopRepository _repository = new CoopRepository();
        private const decimal DeliveryFee = 100.00m;

        public CheckoutForm() : this(new List<ShopForm.CropItem>()) { }

        public CheckoutForm(List<ShopForm.CropItem> cartItems)
        {
            InitializeComponent();
            _cartItems = cartItems ?? new List<ShopForm.CropItem>();
        }

        private Vendor GetActiveVendor()
        {
            if (AppDatabase.CurrentUser is Vendor v) return v;
            var fallback = AppDatabase.Vendors.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void CheckoutForm_Load(object sender, EventArgs e)
        {
            // Revision #24: Remove contact forms and payment term inputs; all transactions are COD
            HideContactAndPaymentTermControls(this);
            PopulateOrderSummary();
        }

        private static void HideContactAndPaymentTermControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RadioButton)
                {
                    c.Visible = false;
                }
                else if (c is Label lbl)
                {
                    string t = lbl.Text.ToLowerInvariant();
                    if (t.Contains("contact") || t.Contains("address") || t.Contains("payment") || t.Contains("gcash") || t.Contains("name"))
                    {
                        lbl.Visible = false;
                    }
                }

                if (c.HasChildren)
                {
                    HideContactAndPaymentTermControls(c);
                }
            }
        }

        private void PopulateOrderSummary()
        {
            dgvOrderItems.Rows.Clear();
            decimal subtotal = 0m;

            foreach (var item in _cartItems)
            {
                decimal rowTotal = item.PricePerKg * item.QuantityKg;
                subtotal += rowTotal;
                dgvOrderItems.Rows.Add(
                    item.Name,
                    $"{item.QuantityKg} kg",
                    $"₱{item.PricePerKg:N2}/kg",
                    $"₱{rowTotal:N2}"
                );
            }

            decimal effectiveDelivery = _cartItems.Count > 0 ? DeliveryFee : 0m;
            lblSubtotalValue.Text = $"₱{subtotal:N2}";
            lblDeliveryFeeValue.Text = $"₱{effectiveDelivery:N2}";
            lblGrandTotalValue.Text = $"₱{(subtotal + effectiveDelivery):N2}";
        }

        private void btnBackToShop_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Return to the shop to select crops first.", "No Items",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Vendor vendor = GetActiveVendor();
            string lastOrderId = string.Empty;

            foreach (var item in _cartItems)
            {
                int nextOrdNum = AppDatabase.VendorOrders
                    .Select(o => int.TryParse(o.OrderID.Replace("ORD-", ""), out int n) ? n : 500)
                    .DefaultIfEmpty(500)
                    .Max() + 1;

                lastOrderId = $"ORD-{nextOrdNum}";
                var preOrder = new VendorPreOrder
                {
                    OrderID = lastOrderId,
                    VendorUsername = vendor.Username,
                    StallName = vendor.StallName,
                    RequestedCrop = item.Name,
                    RequestedWeight = item.QuantityKg,
                    UnitPrice = item.PricePerKg,
                    TotalAmount = Math.Round(item.PricePerKg * item.QuantityKg, 2),
                    PaymentTerm = "COD",
                    DateOrdered = DateTime.Now,
                    Eta = DateTime.Now.AddDays(1),
                    OrderStatus = "Pending",
                    PaymentStatus = "COD - On Delivery"
                };

                _repository.SaveVendorOrder(preOrder);
            }

            MessageBox.Show(
                $"Pre-order confirmed for {vendor.StallName} (Payment Term: Cash on Delivery - COD)!\n" +
                "Your order is now reflected on the Admin Dashboard for Dispatch Allocation.",
                "Order Submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DeliveryTrackerForm tracker = new DeliveryTrackerForm(lastOrderId, vendor.Name, vendor.MarketLocation, vendor.ContactNo, "COD");
            tracker.Show();
            this.Close();
        }

        private void lblBrandTitle_Click(object sender, EventArgs e) { }
        private void lblHeaderSubtitle_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click_1(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}