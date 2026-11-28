// ================= FILE: Form17.cs =================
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
            this.FormClosed += VendorProfileForm_FormClosed;
        }

        private void VendorProfileForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Cast<Form>().All(f => !f.Visible))
            {
                Application.Exit();
            }
        }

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
            Vendor? vendor = AppDatabase.CurrentUser as Vendor;
            if (vendor == null) return;

            string newName = txtVendorName.Text.Trim();
            string newStallName = txtStallName.Text.Trim();
            string newAddress = txtMarketLocation.Text.Trim();
            string newContact = txtMobile.Text.Trim();
            string newEmail = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) ||
                string.IsNullOrWhiteSpace(newStallName) ||
                string.IsNullOrWhiteSpace(newAddress))
            {
                MessageBox.Show("Name, Stall Name, and Market Location cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newAddress))
            {
                MessageBox.Show("Name and Address cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newEmail) || !newEmail.Contains("@") || !newEmail.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (AppDatabase.IsEmailTaken(newEmail, vendor.Role, vendor.DbId))
            {
                MessageBox.Show("This email address is already used by another account.", "Email Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (!newContact.All(char.IsDigit) || newContact.Length < 10 || newContact.Length > 11)
            {
                MessageBox.Show("Contact number must contain numeric digits only (10 to 11 digits).", "Invalid Contact Number",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMobile.Focus();
                return;
            }

            if (AppDatabase.IsContactNoTaken(newContact, vendor.Role, vendor.DbId))
            {
                MessageBox.Show("This contact number is already used by another account.", "Contact Number Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMobile.Focus();
                return;
            }

            bool changingPassword = !string.IsNullOrWhiteSpace(txtNewPassword.Text);
            if (changingPassword)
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
            }

            vendor.Name = newName;
            vendor.StallName = newStallName;
            vendor.MarketLocation = newAddress;
            vendor.Address = newAddress;
            vendor.ContactNo = newContact;
            vendor.Email = newEmail;

            if (changingPassword)
            {
                vendor.Password = txtNewPassword.Text;
            }

            AppDatabase.SaveUserProfile(vendor);

            txtCurrentPassword.Clear();
            txtNewPassword.Clear();

            MessageBox.Show("Profile updated successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void labelTitle_Click(object sender, EventArgs e) { }
        private void panelCardLeft_Paint(object sender, PaintEventArgs e) { }
    }
}