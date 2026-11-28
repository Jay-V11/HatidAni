// ================= FILE: Form16.cs =================
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class FarmerProfileForm : Form
    {
        public FarmerProfileForm()
        {
            InitializeComponent();
            this.FormClosed += FarmerProfileForm_FormClosed;
        }

        private void FarmerProfileForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Cast<Form>().All(f => !f.Visible))
            {
                Application.Exit();
            }
        }

        private Farmer GetActiveFarmer()
        {
            if (AppDatabase.CurrentUser is Farmer f) return f;
            var fallback = AppDatabase.Farmers.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void FarmerProfileForm_Load(object sender, EventArgs e)
        {
            Farmer farmer = GetActiveFarmer();
            lblFarmerName.Text = $"{farmer.Name} (@{farmer.Username})";
            txtFarmerName.Text = farmer.Name;
            txtFarmName.Text = farmer.FarmName;
            txtFarmLocation.Text = farmer.Address;
            txtMobile.Text = farmer.ContactNo;
            txtEmail.Text = farmer.Email;
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form11 farmerdashboard = new Form11();
            farmerdashboard.Show();
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Farmer?farmer = AppDatabase.CurrentUser as Farmer;
            if (farmer == null) return;

            string newName = txtFarmerName.Text.Trim();
            string newFarmName = txtFarmName.Text.Trim();
            string newAddress = txtFarmLocation.Text.Trim();
            string newContact = txtMobile.Text.Trim();
            string newEmail = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) ||
                string.IsNullOrWhiteSpace(newFarmName) ||
                string.IsNullOrWhiteSpace(newAddress))
            {
                MessageBox.Show("Name, Farm Name, and Location cannot be empty.", "Validation Error",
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

            if (AppDatabase.IsEmailTaken(newEmail, farmer.Role, farmer.DbId))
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

            if (AppDatabase.IsContactNoTaken(newContact, farmer.Role, farmer.DbId))
            {
                MessageBox.Show("This contact number is already used by another account.", "Contact Number Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMobile.Focus();
                return;
            }

            bool changingPassword = !string.IsNullOrWhiteSpace(txtNewPassword.Text);
            if (changingPassword)
            {
                if (txtCurrentPassword.Text != farmer.Password)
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

            // All checks passed — commit changes to in-memory object and MySQL
            farmer.Name = newName;
            farmer.FarmName = newFarmName;
            farmer.Address = newAddress;
            farmer.ContactNo = newContact;
            farmer.Email = newEmail;

            if (changingPassword)
            {
                farmer.Password = txtNewPassword.Text;
            }

            AppDatabase.SaveUserProfile(farmer);

            txtCurrentPassword.Clear();
            txtNewPassword.Clear();

            MessageBox.Show("Profile updated successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form11 farmerdashboard = new Form11();
            farmerdashboard.Show();
            this.Close();
        }

        private void txtFarmerName_TextChanged(object sender, EventArgs e) { }
        private void txtFarmLocation_TextChanged(object sender, EventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
    }
}