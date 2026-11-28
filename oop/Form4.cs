using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form4 : Form
    {
        private readonly CoopRepository _repository = new CoopRepository();

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;

            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.Text.Contains("Create", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Visible = false;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your Admin Username and Password.", "Missing Credentials",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserAccount? user = AppDatabase.Authenticate(username, password, UserRole.Admin);
            if (user == null)
            {
                MessageBox.Show("Invalid Admin Username or Password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            if (!user.IsActiveMember)
            {
                MessageBox.Show("This admin account has been deactivated.", "Account Inactive",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            user.RecordLogin();
            _repository.RemoveInactiveMembers();
            AppDatabase.CurrentUser = user;

            if (user.MustChangePassword)
            {
                Form21 resetForm = new Form21(user);
                resetForm.Show();
                this.Hide();
                return;
            }

            Form12 adminDashboard = new Form12();
            adminDashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 homeForm = new Form1();
            homeForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Admin account creation is disabled.", "Access Restricted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form10 forgotForm = new Form10(UserRole.Admin);
            forgotForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form10 forgotForm = new Form10(UserRole.Admin);
            forgotForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1_LinkClicked(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool show = sender is System.Windows.Forms.CheckBox cb && cb.Checked;
            textBox2.UseSystemPasswordChar = !show;
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}