using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        private readonly CoopRepository _repository = new CoopRepository();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your Farmer Username and Password.", "Missing Credentials",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserAccount? user = AppDatabase.Authenticate(username, password, UserRole.Farmer);
            if (user == null)
            {
                MessageBox.Show("Invalid Farmer Username or Password.", "Login Failed",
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
            AppDatabase.CurrentUser = user;

            if (user.MustChangePassword)
            {
                Form19 resetForm = new Form19(user);
                resetForm.Show();
                this.Hide();
                return;
            }

            Form11 farmerDashboard = new Form11();
            farmerDashboard.Show();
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
            Form5 farmerSignup = new Form5();
            farmerSignup.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form8 forgotForm = new Form8(UserRole.Farmer);
            forgotForm.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form8 forgotForm = new Form8(UserRole.Farmer);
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

        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}