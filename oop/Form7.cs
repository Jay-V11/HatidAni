using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 adminloginForm = new Form4();
            adminloginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBox4.Text != textBox5.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match!", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Clear();
                textBox5.Focus();
                return;
            }

            try
            {
                string newID = AppDatabase.GenerateNewID("A");
                string backupPass = "BK-" + newID;

                AppDatabase.Admins.Add(new Admin
                {
                    UserID = newID,
                    Name = textBox1.Text.Trim(),
                    Address = textBox2.Text.Trim(),
                    ContactNo = textBox3.Text.Trim(),
                    Password = textBox4.Text,
                    BackupPassword = backupPass
                });

                MessageBox.Show($"Admin Account created successfully!\n\nAdmin ID: {newID}\nBackup Password: {backupPass}\n\nPlease save these credentials.",
                                "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form4 adminloginForm = new Form4();
                adminloginForm.Show();
                this.Hide();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form7_Load(object sender, EventArgs e)
        {
            textBox4.UseSystemPasswordChar = true;
            textBox5.UseSystemPasswordChar = true;
        }
    }
}
