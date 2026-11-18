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
        private const decimal DeliveryFee = 100.00m;

        public CheckoutForm() : this(new List<ShopForm.CropItem>())
        {
        }

        public CheckoutForm(List<ShopForm.CropItem> cartItems)
        {
            InitializeComponent();
            _cartItems = cartItems ?? new List<ShopForm.CropItem>();
        }
        private Vendor GetActiveVendor()
        {
            return AppDatabase.CurrentUser as Vendor
                ?? AppDatabase.Vendors.OfType<Vendor>().FirstOrDefault(v => v.IsActiveMember)
                ?? new Vendor { UserID = "V-GUEST", Name = "Guest Vendor", MarketLocation = "Metro Manila", ContactNo = "09000000000" };
        }
        private void CheckoutForm_Load(object sender, EventArgs e)
        {


            cmbPaymentTerm.SelectedIndex = 0;
            PopulateOrderSummary();
        }

        private void PopulateOrderSummary()
        {
            dgvOrderItems.Rows.Clear();
            decimal subtotal = 0m;

            if (_cartItems.Count == 0)
            {

                dgvOrderItems.Rows.Add("Water Spinach (Kangkong)", "5 kg", "₱45.00/kg", "₱225.00");
                dgvOrderItems.Rows.Add("Tomato (Kamatis)", "3 kg", "₱80.00/kg", "₱240.00");
                subtotal = 465.00m;
            }
            else
            {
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
            }

            lblSubtotalValue.Text = $"₱{subtotal:N2}";
            lblDeliveryFeeValue.Text = $"₱{DeliveryFee:N2}";
            lblGrandTotalValue.Text = $"₱{(subtotal + DeliveryFee):N2}";
        }

        private void btnBackToShop_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerAddress.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please fill in your Name, Delivery Address, and Contact Number before confirming.",
                    "Missing Vendor Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string generatedOrderId = $"#HA-{new Random().Next(10236, 99999)}";
            DeliveryTrackerForm tracker = new DeliveryTrackerForm(
                generatedOrderId,
                txtCustomerName.Text.Trim(),
                txtCustomerAddress.Text.Trim(),
                txtContactNumber.Text.Trim(),
                cmbPaymentTerm.SelectedItem?.ToString() ?? "GCash"
            );

            tracker.Show();
            this.Hide();
        }

        private void lblBrandTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblHeaderSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}