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
        }

        private Farmer GetActiveFarmer()
        {
            return AppDatabase.CurrentUser as Farmer
                ?? AppDatabase.Farmers.OfType<Farmer>().FirstOrDefault(f => f.IsActiveMember)
                ?? new Farmer { UserID = "F-GUEST", Name = "Guest Farmer", Address = "N/A", ContactNo = "09000000000" };
        }

        private void FarmerProfileForm_Load(object sender, EventArgs e)
        {
            var farmer = GetActiveFarmer();
            lblFarmerName.Text = farmer.Name;
            txtFarmerName.Text = farmer.Name;
            txtFarmName.Text = farmer.FarmName;
            txtFarmLocation.Text = farmer.Address;
            txtMobile.Text = farmer.ContactNo;
            txtEmail.Text = farmer.Email;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                var farmer = GetActiveFarmer();
                farmer.Name = txtFarmerName.Text.Trim();
                farmer.FarmName = txtFarmName.Text.Trim();
                farmer.Address = txtFarmLocation.Text.Trim();
                farmer.ContactNo = txtMobile.Text.Trim();
                farmer.Email = txtEmail.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                {
                    if (txtCurrentPassword.Text != farmer.Password)
                    {
                        MessageBox.Show("Current password is incorrect.", "Security Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    farmer.Password = txtNewPassword.Text;
                }

                lblFarmerName.Text = farmer.Name;
                MessageBox.Show("Farmer profile changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form11 farmerdashboard = new Form11();
            farmerdashboard.Show();
            this.Close();
        }

        private void txtFarmerName_TextChanged(object sender, EventArgs e) { }
        private void txtFarmLocation_TextChanged(object sender, EventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
    }
}