// ================= FILE: Form18.cs =================
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class AdminProfileForm : Form
    {
        public AdminProfileForm() { InitializeComponent(); }

        private Admin GetActiveAdmin()
        {
            if (AppDatabase.CurrentUser is Admin a) return a;
            var fallback = AppDatabase.Admins.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void AdminProfileForm_Load(object sender, EventArgs e)
        {
            Admin admin = GetActiveAdmin();
            lblAdminName.Text = $"Admin (@{admin.Username})";
            txtAdminName.Text = admin.Name;
            txtDepartment.Text = admin.Department;
            txtAccessHub.Text = admin.Address;
            txtMobile.Text = admin.ContactNo;
            txtEmail.Text = admin.Email;
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form12 admindashboard = new Form12();
            admindashboard.Show();
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Admin admin = GetActiveAdmin();

            if (string.IsNullOrWhiteSpace(txtAdminName.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtAccessHub.Text))
            {
                MessageBox.Show("Admin Name, Department, and Address cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                if (txtCurrentPassword.Text != admin.Password)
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

                admin.Password = txtNewPassword.Text;
            }

            admin.Name = txtAdminName.Text.Trim();
            admin.Department = txtDepartment.Text.Trim();
            admin.Address = txtAccessHub.Text.Trim();
            admin.ContactNo = txtMobile.Text.Trim();
            admin.Email = txtEmail.Text.Trim();

            lblAdminName.Text = $"Admin (@{admin.Username})";
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();

            MessageBox.Show("Admin profile changes saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtAdminName_TextChanged(object sender, EventArgs e) { }
        private void txtAccessHub_TextChanged(object sender, EventArgs e) { }
        private void txtDepartment_TextChanged(object sender, EventArgs e) { }
        private void pictureBoxAvatar_Click(object sender, EventArgs e) { }
    }
}