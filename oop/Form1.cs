namespace oop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowRoleLogin(new Form4());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowRoleLogin(new Form2());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowRoleLogin(new Form3());
        }

        private void ShowRoleLogin(Form loginForm)
        {
            Hide();
            using (loginForm)
            {
                loginForm.ShowDialog(this);
            }

            Show();
            Activate();
        }
    }
}
