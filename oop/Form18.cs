using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class AdminProfileForm : Form
    {
        public AdminProfileForm()
        {
            InitializeComponent();
        }
        private Admin GetActiveAdmin()
        {
            return AppDatabase.CurrentUser as Admin
                ?? AppDatabase.Admins.OfType<Admin>().FirstOrDefault()
                ?? new Admin { UserID = "Admin01", Name = "System Admin", Address = "Main Hub", ContactNo = "09000000000" };
        }
        private void AdminProfileForm_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form12 admindashboard = new Form12();
            admindashboard.Show();
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Admin profile changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtAdminName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAccessHub_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDepartment_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBoxAvatar_Click(object sender, EventArgs e)
        {

        }
    }
}