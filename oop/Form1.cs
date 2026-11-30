namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => { if (Application.OpenForms.Cast<Form>().All(f => !f.Visible)) Application.Exit(); };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 farmerloginForm = new Form2();
            farmerloginForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 vendorloginForm = new Form3();
            vendorloginForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 adminloginForm = new Form4();
            adminloginForm.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
             this.BeginInvoke(new Action(() => this.ActiveControl = null));
        }
    }
}
