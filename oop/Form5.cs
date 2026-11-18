using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 farmerloginForm = new Form2();
            farmerloginForm.Show();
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
                string newID = AppDatabase.GenerateNewID("F");
                string backupPass = "BK-" + newID;

                AppDatabase.Farmers.Add(new Farmer
                {
                    UserID = newID,
                    Name = textBox1.Text.Trim(),
                    Address = textBox2.Text.Trim(),
                    ContactNo = textBox3.Text.Trim(),
                    Password = textBox4.Text,
                    BackupPassword = backupPass
                });

                MessageBox.Show($"Farmer Account created successfully!\n\nFarmer ID: {newID}\nBackup Password: {backupPass}\n\nPlease save these credentials.",
                                "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form2 farmerloginForm = new Form2();
                farmerloginForm.Show();
                this.Hide();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            textBox4.UseSystemPasswordChar = true;
            textBox5.UseSystemPasswordChar = true;
        }
    }
}
