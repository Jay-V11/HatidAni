using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form10 : Form
    {
        public Form10()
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
            string inputBackup = textBox5.Text.Trim();

            if (string.IsNullOrEmpty(inputBackup))
            {
                MessageBox.Show("Please enter your Backup Password.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = AppDatabase.Admins.FirstOrDefault(a => a.BackupPassword == inputBackup);

            if (account == null)
            {
                MessageBox.Show("Incorrect Backup Password. Access denied.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Clear();
                textBox5.Focus();
                return;
            }

            MessageBox.Show($"Backup Password verified!\n\nAdmin Name: {account.Name}\nAdmin ID: {account.UserID}\nYour Password is: {account.Password}",
                            "Account Recovered", MessageBoxButtons.OK, MessageBoxIcon.Information);

           
        }
    }
}
