using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class VendorProfileForm : Form
    {
        public VendorProfileForm()
        {
            InitializeComponent();
        }

        private Vendor GetActiveVendor()
        {
            return AppDatabase.CurrentUser as Vendor
                ?? AppDatabase.Vendors.OfType<Vendor>().FirstOrDefault(v => v.IsActiveMember)
                ?? new Vendor { UserID = "V-GUEST", Name = "Guest Vendor", MarketLocation = "Metro Manila", ContactNo = "09000000000" };
        }

        private void VendorProfileForm_Load(object sender, EventArgs e)
        {
            var vendor = GetActiveVendor();
            lblVendorName.Text = vendor.Name;
            txtVendorName.Text = vendor.Name;
            txtStallName.Text = vendor.StallName;
            txtMarketLocation.Text = vendor.MarketLocation;
            txtCreditBalance.Text = $"\u20B1{vendor.CreditBalanceLista:N2}";
            txtCreditBalance.ReadOnly = true;
            txtMobile.Text = vendor.ContactNo;
            txtEmail.Text = vendor.Email;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                var vendor = GetActiveVendor();
                vendor.Name = txtVendorName.Text.Trim();
                vendor.StallName = txtStallName.Text.Trim();
                vendor.MarketLocation = txtMarketLocation.Text.Trim();
                vendor.ContactNo = txtMobile.Text.Trim();
                vendor.Email = txtEmail.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                {
                    if (txtCurrentPassword.Text != vendor.Password)
                    {
                        MessageBox.Show("Current password is incorrect.", "Security Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    vendor.Password = txtNewPassword.Text;
                }

                lblVendorName.Text = vendor.Name;
                MessageBox.Show("Vendor profile changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void labelTitle_Click(object sender, EventArgs e) { }
        private void panelCardLeft_Paint(object sender, PaintEventArgs e) { }
    }
}