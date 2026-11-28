using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            SetupRegistrationFields();
        }

        private List<TextBox> GetOrderedInputBoxes()
        {
            return this.Controls
                .OfType<TextBox>()
                .OrderBy(t => t.Top)
                .ToList();
        }

        private void SetupRegistrationFields()
        {
            var boxes = GetOrderedInputBoxes();
            // Row 0: Username | Row 1: Email | Row 2: Stall Name | Row 3: Market Location
            // Row 4: Contact  | Row 5: Password | Row 6: Confirm Password
            if (boxes.Count >= 7)
            {
                boxes[4].MaxLength = 11;
                boxes[4].KeyPress -= ContactBox_KeyPress;
                boxes[4].KeyPress += ContactBox_KeyPress;

                boxes[5].UseSystemPasswordChar = true;
                boxes[6].UseSystemPasswordChar = true;
            }
        }

        private static void ContactBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            SetupRegistrationFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var boxes = GetOrderedInputBoxes();
            if (boxes.Count < 7)
            {
                MessageBox.Show("Form input fields are missing.", "Form Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string username = boxes[0].Text.Trim();
            string email = boxes[1].Text.Trim();
            string stallName = boxes[2].Text.Trim();
            string marketLocation = boxes[3].Text.Trim();
            string contactNo = boxes[4].Text.Trim();
            string password = boxes[5].Text;
            string confirmPassword = boxes[6].Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(stallName) ||
                string.IsNullOrWhiteSpace(marketLocation) ||
                string.IsNullOrWhiteSpace(contactNo) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please complete all required Vendor registration fields.", "Incomplete Form",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Contains("@") || username.Contains(" "))
            {
                MessageBox.Show("Username must not contain '@' or spaces.", "Invalid Username",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[0].Focus();
                return;
            }

            if (AppDatabase.IsUsernameTaken(username))
            {
                MessageBox.Show($"The username '{username}' is already taken. Please choose another.", "Username Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[0].Focus();
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[1].Focus();
                return;
            }

            if (AppDatabase.IsEmailTaken(email))
            {
                MessageBox.Show("This email address is already registered to another account.", "Email Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[1].Focus();
                return;
            }

            if (!contactNo.All(char.IsDigit) || contactNo.Length < 10 || contactNo.Length > 11)
            {
                MessageBox.Show("Contact number must contain numeric digits only (10 to 11 digits).", "Invalid Contact Number",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[4].Focus();
                return;
            }

            if (AppDatabase.IsContactNoTaken(contactNo))
            {
                MessageBox.Show("This contact number is already registered to another account.", "Contact Number Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[4].Focus();
                return;
            }


            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.", "Weak Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[5].Focus();
                return;
            }

            if (confirmPassword != password)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boxes[6].Focus();
                return;
            }

            string backupPassword = AppDatabase.GenerateBackupPassword();

            var newVendor = new Vendor
            {
                Username = username,
                Name = username,
                StallName = stallName,
                MarketLocation = marketLocation,
                Address = marketLocation,
                ContactNo = contactNo,
                Email = email,
                Password = password,
                BackupPassword = backupPassword,
                LastLoginDate = DateTime.Now,
                IsActiveMember = true
            };

            AppDatabase.RegisterVendor(newVendor);

            MessageBox.Show(
                $"Vendor account created successfully!\n\n" +
                $"Username: {newVendor.Username}\n" +
                $"Password: {newVendor.Password}\n" +
                $"Backup Password: {newVendor.BackupPassword}\n\n" +
                "Please save your Backup Password. You can log in using either your Password or Backup Password.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Form3 loginForm = new Form3();
            loginForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 loginForm = new Form3();
            loginForm.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool show = sender is System.Windows.Forms.CheckBox cb && cb.Checked;
            var boxes = GetOrderedInputBoxes();
            if (boxes.Count >= 7)
            {
                boxes[5].UseSystemPasswordChar = !show;
                boxes[6].UseSystemPasswordChar = !show;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
    }
}