// ================= FILE: Form18.cs =================
using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class AdminProfileForm : Form
    {
        public AdminProfileForm()
        {
            InitializeComponent();
            this.FormClosed += AdminProfileForm_FormClosed;
        }

        private void AdminProfileForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Cast<Form>().All(f => !f.Visible))
            {
                Application.Exit();
            }
        }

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
            lblAdminName.Text = $"{admin.Name} (@{admin.Username})";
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
            Admin? admin = AppDatabase.CurrentUser as Admin;
            if (admin == null) return;

            string newName = txtAdminName.Text.Trim();
            string newDepartment = txtDepartment.Text.Trim();
            string newAddress = txtAccessHub.Text.Trim();
            string newContact = txtMobile.Text.Trim();
            string newEmail = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) ||
                 string.IsNullOrWhiteSpace(newDepartment) ||
                 string.IsNullOrWhiteSpace(newAddress))
            {
                MessageBox.Show("Name, Department, and Address cannot be empty.", "Validation Error",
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

            if (AppDatabase.IsEmailTaken(newEmail, admin.Role, admin.DbId))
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

            if (AppDatabase.IsContactNoTaken(newContact, admin.Role, admin.DbId))
            {
                MessageBox.Show("This contact number is already used by another account.", "Contact Number Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMobile.Focus();
                return;
            }

            bool changingPassword = !string.IsNullOrWhiteSpace(txtNewPassword.Text);
            if (changingPassword)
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
            }

            admin.Name = newName;
            admin.Department = newDepartment;
            admin.Address = newAddress;
            admin.ContactNo = newContact;
            admin.Email = newEmail;

            if (changingPassword)
            {
                admin.Password = txtNewPassword.Text;
            }

            AppDatabase.SaveUserProfile(admin);

            txtCurrentPassword.Clear();
            txtNewPassword.Clear();

            MessageBox.Show("Profile updated successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form12 admindashboard = new Form12();
            admindashboard.Show();
            this.Close();
        }

        private void txtAdminName_TextChanged(object sender, EventArgs e) { }
        private void txtAccessHub_TextChanged(object sender, EventArgs e) { }
        private void txtDepartment_TextChanged(object sender, EventArgs e) { }
        private void pictureBoxAvatar_Click(object sender, EventArgs e) { }
    }
}