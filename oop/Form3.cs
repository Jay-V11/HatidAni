using System;
using System.Windows.Forms;
using HatidAni;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        private readonly CoopRepository _repository = new CoopRepository();

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your Vendor Username and Password.", "Missing Credentials",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserAccount? user = AppDatabase.Authenticate(username, password, UserRole.Vendor);
            if (user == null)
            {
                MessageBox.Show("Invalid Vendor Username or Password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            if (!user.IsActiveMember || !user.CheckInactivity())
            {
                if (user.IsActiveMember)
                {
                    _repository.RemoveInactiveMembers();
                }
                MessageBox.Show("This account has been deactivated due to prolonged inactivity.", "Account Inactive",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            user.RecordLogin();
            _repository.RemoveInactiveMembers();
            AppDatabase.VendorCart.Clear();
            AppDatabase.CurrentUser = user;

            if (user.MustChangePassword)
            {
                Form20 resetForm = new Form20(user);
                resetForm.Show();
                this.Hide();
                return;
            }

            ShopForm vendorShop = new ShopForm();
            vendorShop.Show();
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
            Form6 vendorSignup = new Form6();
            vendorSignup.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form9 forgotForm = new Form9(UserRole.Vendor);
            forgotForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form9 forgotForm = new Form9(UserRole.Vendor);
            forgotForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1_LinkClicked(sender, e);
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            button3_Click(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool show = sender is System.Windows.Forms.CheckBox cb && cb.Checked;
            textBox2.UseSystemPasswordChar = !show;
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}