using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HatidAni;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form19 : Form
    {
        private readonly UserAccount? _user;
        public Form19()
        {
            InitializeComponent();
        }
        public Form19(UserAccount user) : this()
        {
            _user = user;
        }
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
                textBox1.Focus();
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
                _user.RecordLogin();
                AppDatabase.CurrentUser = _user;
            }

            MessageBox.Show("Password updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form11 homeForm = new Form11();
            homeForm.Show();
            this.Hide();
        }

        private void Form19_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form8 forgotpassword = new Form8(UserRole.Farmer);
            forgotpassword.Show();
            this.Hide();
        }
    }
}

