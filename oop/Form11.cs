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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }
        private Farmer GetActiveFarmer()
        {
            return AppDatabase.CurrentUser as Farmer
                ?? AppDatabase.Farmers.OfType<Farmer>().FirstOrDefault(f => f.IsActiveMember)
                ?? new Farmer { UserID = "F-GUEST", Name = "Guest Farmer", Address = "N/A", ContactNo = "09000000000" };
        }

        private void RefreshFarmerInventoryGrid()
        {
            if (dgvListings == null || dgvListings.Columns.Count < 5) return;
            dgvListings.Rows.Clear();
            foreach (var batch in AppDatabase.Inventory)
            {
                string statusText = $"{batch.QciStatus} ({batch.GetRemainingDays()}d shelf life)";
                dgvListings.Rows.Add(
                    batch.Category,
                    batch.CropType,
                    $"{batch.WeightKg:N0} kg",
                    $"\u20B1{batch.PricePerKg:N2}",
                    statusText
                );
            }
        }
        private void Form11_Load(object sender, EventArgs e)
        {
            try
            {
                if (dgvListings != null)
                {

                    dgvListings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
                    dgvListings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);


                    dgvListings.RowTemplate.Height = 35;
                    dgvListings.ColumnHeadersHeight = 45;


                    dgvListings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 67, 44);
                    dgvListings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgvListings.EnableHeadersVisualStyles = false;
                    dgvListings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 245);

                    if (dgvListings.Rows.Count == 0)
                    {
                        dgvListings.Rows.Add("Leafy Greens", "Pechay Tagalog", "150 kg", "₱45.00", "In Stock");
                        dgvListings.Rows.Add("Grains & Cereals", "Sinandomeng Rice", "1,200 kg", "₱52.00", "In Stock");
                        dgvListings.Rows.Add("Root Crops", "Kamote (Sweet Potato)", "350 kg", "₱40.00", "In Stock");
                        dgvListings.Rows.Add("Legumes", "Sitaw (Yardlong Bean)", "85 kg", "₱60.00", "In Stock");
                        dgvListings.Rows.Add("Fruit Vegetables", "Kamatis (Roma Tomato)", "210 kg", "₱75.00", "In Stock");
                    }
                }

                if (cmbCropType != null && cmbCropType.Items.Count > 0)
                {
                    cmbCropType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCrop_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtVariety.Text))
                {
                    MessageBox.Show("Please enter a valid crop variety name.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVariety.Focus();
                    return;
                }


                if (!decimal.TryParse(txtQuantity.Text.Replace("kg", "").Trim(), out decimal qty) || qty < 0)
                {
                    MessageBox.Show("Please enter a valid numeric quantity.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text.Replace("₱", "").Trim(), out decimal price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid numeric price.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }


                string cropType = cmbCropType.SelectedItem?.ToString() ?? "General";
                string variety = txtVariety.Text.Trim();
                string formattedStock = qty.ToString("N0") + " kg";
                string formattedPrice = "₱" + price.ToString("N2");

                dgvListings.Rows.Add(cropType, variety, formattedStock, formattedPrice, "In Stock");

                MessageBox.Show("New crop successfully added to listings!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                txtVariety.Clear();
                txtQuantity.Text = "0.00";
                txtPrice.Text = "0.00";
                txtHarvestDate.Text = "October 2026";
                cmbCropType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the crop: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblListingsHeader_Click(object sender, EventArgs e)
        {

        }

        private void dgvListings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnToggleListings_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 homeForm = new Form1();
            homeForm.Show();
            this.Hide();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            FarmerProfileForm profileform = new FarmerProfileForm();
            profileform.Show();
            this.Close();
        }
    }
}