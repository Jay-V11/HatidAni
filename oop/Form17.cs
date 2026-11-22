// ================= FILE: Form17.cs =================
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class VendorProfileForm : Form
    {
        public VendorProfileForm() { InitializeComponent(); }

        private Vendor GetActiveVendor()
        {
            if (AppDatabase.CurrentUser is Vendor v) return v;
            var fallback = AppDatabase.Vendors.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void VendorProfileForm_Load(object sender, EventArgs e)
        {
            Vendor vendor = GetActiveVendor();
            lblVendorName.Text = $"{vendor.Name} (@{vendor.Username})";
            txtVendorName.Text = vendor.Name;
            txtStallName.Text = vendor.StallName;
            txtMarketLocation.Text = string.IsNullOrWhiteSpace(vendor.MarketLocation) ? vendor.Address : vendor.MarketLocation;
            txtMobile.Text = vendor.ContactNo;
            txtEmail.Text = vendor.Email;
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Vendor vendor = GetActiveVendor();

            if (string.IsNullOrWhiteSpace(txtVendorName.Text) ||
                string.IsNullOrWhiteSpace(txtStallName.Text) ||
                string.IsNullOrWhiteSpace(txtMarketLocation.Text))
            {
                MessageBox.Show("Vendor Name, Stall Name, and Market Location cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                if (txtCurrentPassword.Text != vendor.Password)
                {
                    MessageBox.Show("Current Password is incorrect.", "Security Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCurrentPassword.Focus();
                    return;
                }

                if (txtNewPassword.Text.Length < 8)
                {
                    MessageBox.Show("New Password must be at least 8 characters long.", "Weak Password",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPassword.Focus();
                    return;
                }

                vendor.Password = txtNewPassword.Text;
            }

            vendor.Name = txtVendorName.Text.Trim();
            vendor.StallName = txtStallName.Text.Trim();
            vendor.MarketLocation = txtMarketLocation.Text.Trim();
            vendor.Address = vendor.MarketLocation;
            vendor.ContactNo = txtMobile.Text.Trim();
            vendor.Email = txtEmail.Text.Trim();

            foreach (var ord in AppDatabase.VendorOrders.Where(o => o.VendorUsername == vendor.Username))
            {
                ord.StallName = vendor.StallName;
            }

            lblVendorName.Text = $"{vendor.Name} (@{vendor.Username})";
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();

            MessageBox.Show("Vendor profile changes saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelTitle_Click(object sender, EventArgs e) { }
        private void panelCardLeft_Paint(object sender, PaintEventArgs e) { }
    }
}