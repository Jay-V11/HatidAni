// ================= FILE: Form16.cs =================
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class FarmerProfileForm : Form
    {
        public FarmerProfileForm() { InitializeComponent(); }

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
            Farmer farmer = GetActiveFarmer();

            if (string.IsNullOrWhiteSpace(txtFarmerName.Text) ||
                string.IsNullOrWhiteSpace(txtFarmName.Text) ||
                string.IsNullOrWhiteSpace(txtFarmLocation.Text))
            {
                MessageBox.Show("Name, Farm Name, and Location cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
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

                farmer.Password = txtNewPassword.Text;
            }

            farmer.Name = txtFarmerName.Text.Trim();
            farmer.FarmName = txtFarmName.Text.Trim();
            farmer.Address = txtFarmLocation.Text.Trim();
            farmer.ContactNo = txtMobile.Text.Trim();
            farmer.Email = txtEmail.Text.Trim();

            foreach (var batch in AppDatabase.Inventory.Where(b => b.FarmerUsername == farmer.Username))
            {
                batch.FarmerName = farmer.Name;
            }

            lblFarmerName.Text = $"{farmer.Name} (@{farmer.Username})";
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();

            MessageBox.Show("Farmer profile changes saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtFarmerName_TextChanged(object sender, EventArgs e) { }
        private void txtFarmLocation_TextChanged(object sender, EventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
    }
}