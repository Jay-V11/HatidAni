using System;
using System.Windows.Forms;

namespace HatidAni
{
    public partial class DeliveryTrackerForm : Form
    {
        public DeliveryTrackerForm()
        {
            InitializeComponent();
        }

        public DeliveryTrackerForm(string orderId, string customerName, string address, string contact, string paymentMethod)
            : this()
        {
            lblOrderId.Text = $"ORDER ID: {orderId}";
            lblCustNameVal.Text = customerName;
            lblAddressVal.Text = address;
            lblContactVal.Text = contact;
            lblPaymentVal.Text = paymentMethod;
            lblLastUpdatedVal.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " PST";
            lblEstDeliveryVal.Text = DateTime.Now.AddDays(1).ToString("MMMM dd, yyyy") + " (Morning)";

            txtMilestonesLog.Text =
                $"{DateTime.Now:yyyy-MM-dd HH:mm} PST | Order {orderId} confirmed and queued for dispatch allocation at HatidAni Warehouse (Quezon City Hub).\n\n" +
                $"{DateTime.Now.AddMinutes(-5):yyyy-MM-dd HH:mm} PST | Payment method ({paymentMethod}) verified.";
        }

        private void DeliveryTrackerForm_Load(object sender, EventArgs e)
        {
            
        }

        private void btnNavShop_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }

        private void btnBackToCheckout_Click(object sender, EventArgs e)
        {
            CheckoutForm checkout = new CheckoutForm();
            checkout.Show();
            this.Close();
        }

        private void btnViewOrderDetails_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"{lblOrderId.Text}\n" +
                $"Status: {lblOrderStatusVal.Text}\n" +
                $"Customer: {lblCustNameVal.Text}\n" +
                $"Delivery Location: {lblAddressVal.Text}\n" +
                $"Payment Term: {lblPaymentVal.Text}",
                "Order Allocation Receipt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        
    }
}