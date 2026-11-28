using System;
using System.Windows.Forms;
using HatidAni;

namespace WinFormsApp1
{
    public partial class Form20 : Form
    {
        private readonly UserAccount? _user;

        public Form20()
        {
            InitializeComponent();
        }

        public Form20(UserAccount user) : this()
        {
            _user = user;
        }

        private void Form20_Load(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string newPassword = textBox5.Text;
            string confirmPassword = textBox1.Text;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("New Password is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return;
            }

            if (newPassword.Length < 8)
            {
                MessageBox.Show("New Password must be at least 8 characters long.", "Weak Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return;
            }

            if (_user != null && newPassword == _user.Password)
            {
                MessageBox.Show("New Password cannot be the same as your temporary password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New Password and Confirm Password do not match.", "Password Mismatch",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Clear();
                textBox1.Focus();
                return;
            }

            if (_user != null)
            {
                AppDatabase.UpdateUserPassword(_user, newPassword, false);
                AppDatabase.VendorCart.Clear();
                _user.RecordLogin();
                AppDatabase.CurrentUser = _user;
            }

            MessageBox.Show("Password updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShopForm vendordashboard = new ShopForm();
            vendordashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form9 forgotpassword = new Form9(UserRole.Vendor);
            forgotpassword.Show();
            this.Hide();
        }
    }
}