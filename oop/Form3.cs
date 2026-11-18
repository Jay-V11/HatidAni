using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HatidAni;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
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
            Form9 forgotvendorForm = new Form9();
            forgotvendorForm.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 createvendorForm = new Form6();
            createvendorForm.Show();
            this.Hide();
        }

        
       private void button1_Click(object sender, EventArgs e)
        {
            new CoopRepository().RemoveInactiveMembers();

            string inputIDOrName = textBox1.Text.Trim();
            string inputPassword = textBox2.Text;

            if (string.IsNullOrWhiteSpace(inputIDOrName) || string.IsNullOrWhiteSpace(inputPassword))
            {
                MessageBox.Show("Please enter your Vendor ID/Name and Password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = AppDatabase.Vendors.FirstOrDefault(v =>
                v.IsActiveMember &&
                (v.UserID.Equals(inputIDOrName, StringComparison.OrdinalIgnoreCase) ||
                 v.Name.Equals(inputIDOrName, StringComparison.OrdinalIgnoreCase)) &&
                v.Password == inputPassword);

            if (account != null)
            {
                AppDatabase.CurrentUser = account;
                ShopForm vendordashboard = new ShopForm();
                vendordashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials or your account is no longer active.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }
    }
}
