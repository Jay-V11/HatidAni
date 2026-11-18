using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputID = textBox1.Text.Trim();
            string inputPass = textBox2.Text;

            if (string.IsNullOrEmpty(inputID) || string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("Please enter both your Farmer ID and Password.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = AppDatabase.Farmers.FirstOrDefault(a => a.UserID.Equals(inputID, StringComparison.OrdinalIgnoreCase));

            if (account == null)
            {
                MessageBox.Show("Farmer ID not found. Please check your ID or click 'Create Account'.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (account.Password != inputPass)
            {
                MessageBox.Show("Wrong password! Please try again or click 'Forgot Password'.", "Incorrect Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            MessageBox.Show($"Welcome back, {account.Name}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form11 homeForm = new Form11();
            homeForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 homeForm = new Form1();
            homeForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form8 forgotfarmerForm = new Form8();
            forgotfarmerForm.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form5 createfarmerForm = new Form5();
            createfarmerForm.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }
    }
}
