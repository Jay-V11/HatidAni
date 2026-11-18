using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 homeForm = new Form1();
            homeForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form10 forgotadminForm = new Form10();
            forgotadminForm.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form7 createadminForm = new Form7();
            createadminForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputID = textBox1.Text.Trim();
            string inputPass = textBox2.Text;

            if (string.IsNullOrEmpty(inputID) || string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("Please enter both Admin ID and Password.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = AppDatabase.Admins.FirstOrDefault(a => a.UserID.Equals(inputID, StringComparison.OrdinalIgnoreCase));

            if (account == null)
            {
                MessageBox.Show("Admin ID not found.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (account.Password != inputPass)
            {
                MessageBox.Show("Incorrect Admin password! Please try again.", "Incorrect Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            MessageBox.Show($"Access Granted. Welcome, {account.Name}!", "Admin Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form12 admindashboardForm = new Form12();
            admindashboardForm.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }
    }
}
