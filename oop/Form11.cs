using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HatidAni;

namespace WinFormsApp1
{
    public partial class Form11 : BaseTransactionForm
    {
        private readonly CoopRepository _repository = new CoopRepository();

        public Form11()
        {
            InitializeComponent();
            this.FormClosed += Form11FormClosed;
        }

        private Farmer GetActiveFarmer()
        {
            if (AppDatabase.CurrentUser is Farmer f) return f;
            var fallback = AppDatabase.Farmers.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void Form11_Load(object? sender, EventArgs e)
        {
            try
            {
                Farmer farmer = GetActiveFarmer();
                lblUser.Text = $"👤 @{farmer.Username}";
                lblFarmerName.Text = $"{farmer.Name} ({farmer.FarmName})";
                lblFarmerInfo.Text = $"Username: @{farmer.Username} | Location: {farmer.Address} | 📞 {farmer.ContactNo}";

                HideLegacyControls(this);
                FixBannerLayout();

                if (cmbCropType != null)
                {
                    if (cmbCropType != null)
                    {
                        cmbCropType.DropDownStyle = ComboBoxStyle.DropDown;
                        cmbCropType.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        cmbCropType.AutoCompleteSource = AutoCompleteSource.ListItems;
                        cmbCropType.Items.Clear();
                        cmbCropType.Items.AddRange(new object[] { "Perishables", "Root Crops", "Grains" });
                        cmbCropType.SelectedIndex = 0;
                        UpdateVarietyAutoComplete();
                    }
                }

                if (dgvListings != null)
                {
                    dgvListings.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                    dgvListings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                    dgvListings.RowTemplate.Height = 36;
                    dgvListings.ColumnHeadersHeight = 45;
                    dgvListings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 67, 44);
                    dgvListings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgvListings.EnableHeadersVisualStyles = false;
                    dgvListings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 245);
                    dgvListings.ReadOnly = true;
                    dgvListings.AllowUserToDeleteRows = false;
                    dgvListings.RowHeadersVisible = false;

                    if (dgvListings.Columns.Count >= 8)
                    {
                        dgvListings.Columns[0].HeaderText = "QCI Status";
                        dgvListings.Columns[1].HeaderText = "Grade / Reason";
                        dgvListings.Columns[2].HeaderText = "Crop Type";
                        dgvListings.Columns[3].HeaderText = "Variety";
                        dgvListings.Columns[4].HeaderText = "Weight";
                        dgvListings.Columns[5].HeaderText = "QCI SRP/kg";
                        dgvListings.Columns[6].HeaderText = "Harvest Date";
                        dgvListings.Columns[7].HeaderText = "Remaining Days";
                    }
                }

                if (string.IsNullOrWhiteSpace(txtHarvestDate.Text))
                {
                    txtHarvestDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                }

                RefreshFarmerListings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory: {ex.Message}", "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Form11FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Cast<Form>().All(f => !f.Visible))
            {
                Application.Exit();
            }
        }

        private void HideLegacyControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn && btn != btnAddCrop && btn != button1 && btn != button7)
                {
                    string t = btn.Text.ToLowerInvariant();
                    if (t.Contains("stock") || t.Contains("listing") || t.Contains("status") || t.Contains("entry"))
                    {
                        btn.Visible = false;
                    }
                }
                else if (ctrl.Name.Contains("Price", StringComparison.OrdinalIgnoreCase))
                {
                    ctrl.Visible = false;
                }

                if (ctrl.HasChildren)
                {
                    HideLegacyControls(ctrl);
                }
            }
        }
        private void FixBannerLayout()
        {
            // Keep Profile (button7) and Logout (button1) pinned to the right of pnlBanner
            int rightPadding = 24;
            int buttonSpacing = 10;

            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            button1.Location = new Point(pnlBanner.ClientSize.Width - button1.Width - rightPadding, button1.Location.Y);
            button7.Location = new Point(button1.Left - button7.Width - buttonSpacing, button7.Location.Y);

            // Keep user dropdown badge inside the visible 1920px header
            pnlUserDropdown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlUserDropdown.Location = new Point(pnlHeader.ClientSize.Width - pnlUserDropdown.Width - rightPadding, 17);
        }
        private void RefreshFarmerListings()
        {
            if (dgvListings == null) return;
            Farmer farmer = GetActiveFarmer();

            dgvListings.Rows.Clear();
            var farmerBatches = AppDatabase.Inventory
                .Where(b => b.FarmerUsername.Equals(farmer.Username, StringComparison.OrdinalIgnoreCase));

            foreach (var b in farmerBatches)
            {
                string qciStatus = AppDatabase.GetBatchQciStatus(b.BatchID);
                string gradeOrReason = qciStatus == "Approved"
                    ? AppDatabase.GetBatchGrade(b.BatchID)
                    : qciStatus == "Rejected"
                        ? $"Rejected: {b.CancellationReason}"
                        : "Awaiting QCI";

                decimal srp = AppDatabase.GetBatchSRP(b.BatchID);
                string srpDisplay = srp > 0 ? $"₱{srp:N2}" : "Pending QCI";
                string remainingDaysDisplay = b.IsCancelled ? "Cancelled" : $"{b.GetRemainingDays()} days left";

                dgvListings.Rows.Add(
                    qciStatus,
                    gradeOrReason,
                    b.Category,
                    b.Variety,
                    $"{b.WeightKg:N0} kg",
                    srpDisplay,
                    b.HarvestDate.ToString("yyyy-MM-dd"),
                    remainingDaysDisplay
                );
            }
        }

        public override void ProcessSubmit()
        {
            btnAddCrop_Click(this, EventArgs.Empty);
        }

        private void btnAddCrop_Click(object sender, EventArgs e)
        {
            try
            {
                string[] validTypes = { "Perishables", "Root Crops", "Grains" };
                string? matchedCategory = validTypes.FirstOrDefault(t =>
                    t.Equals(cmbCropType.Text.Trim(), StringComparison.OrdinalIgnoreCase));

                if (matchedCategory == null)
                {
                    MessageBox.Show("Please select a valid Crop Type (Perishables, Root Crops, or Grains).", "Invalid Crop Type",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCropType.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtVariety.Text))
                {
                    MessageBox.Show("Please enter a valid crop variety name.", "Missing Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVariety.Focus();
                    return;
                }

                string rawQty = txtQuantity.Text.Replace("kg", "").Replace(",", "").Trim();
                if (!decimal.TryParse(rawQty, out decimal qty) || qty <= 0)
                {
                    MessageBox.Show("Please enter a valid numeric quantity greater than 0.", "Invalid Format",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!TryParseHarvestDate(txtHarvestDate.Text.Trim(), out DateTime harvestDate))
                {
                    MessageBox.Show(
                        "Please enter a valid Harvest Date (e.g., 2026-11-22).",
                        "Invalid Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtHarvestDate.Focus();
                    return;
                }

                Farmer farmer = GetActiveFarmer();
                string cropType = matchedCategory ?? "Perishables";
                string variety = txtVariety.Text.Trim();

                ProduceBatch newBatch = AppDatabase.CreateBatch(
                    farmer.Username,
                    farmer.Name,
                    cropType,
                    variety,
                    qty,
                    harvestDate
                );

                _repository.SaveProduceBatch(newBatch);
                RefreshFarmerListings();

                MessageBox.Show(
                    $"Batch {newBatch.BatchID} submitted for Quality Control Inspection!\n\n" +
                    $"Variety: {newBatch.Variety} ({newBatch.Category})\n" +
                    $"Remaining Shelf Life: {newBatch.GetRemainingDays()} days (Expires {newBatch.ExpiryDate:yyyy-MM-dd})\n" +
                    "Suggested Retail Price (SRP) will automatically reflect once QCI assigns a quality grade.",
                    "Crop Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtVariety.Clear();
                txtQuantity.Text = "0.00";
                txtHarvestDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                cmbCropType.SelectedIndex = 0;
                txtVariety.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the crop: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool TryParseHarvestDate(string input, out DateTime parsedDate)
        {
            string[] formats = { "yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy", "MMMM dd, yyyy", "MMM dd, yyyy" };
            return DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)
                || DateTime.TryParse(input, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedDate);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppDatabase.CurrentUser = null;
            Form1 homeForm = new Form1();
            homeForm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FarmerProfileForm profileform = new FarmerProfileForm();
            profileform.Show();
            this.Close();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void lblListingsHeader_Click(object sender, EventArgs e) { }
        private void dgvListings_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pnlBanner_Paint(object sender, PaintEventArgs e) { }
        private void txtHarvestDate_TextChanged(object sender, EventArgs e) { }
        private void lblPrice_Click(object sender, EventArgs e) { }
        private void pnlEntryCard_Paint(object sender, PaintEventArgs e) { }

        private void txtVariety_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCropType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateVarietyAutoComplete();
        }
        private void UpdateVarietyAutoComplete()
        {
            if (txtVariety == null) return;

            var suggestions = new AutoCompleteStringCollection();
            string cropType = cmbCropType.SelectedItem?.ToString() ?? cmbCropType.Text.Trim();

            switch (cropType)
            {
                case "Perishables":
                    suggestions.AddRange(new string[]
                    {
                "Chinese Cabbage (Pechay)",
                "Kamatis (Tomato)",
                "Talong (Eggplant)",
                "Sitaw (String Beans)",
                "Ampalaya (Bitter Gourd)",
                "Repolyo (Cabbage)",
                "Okra",
                "Sayote (Chayote)"
                    });
                    break;

                case "Root Crops":
                    suggestions.AddRange(new string[]
                    {
                "Karot (Carrot)",
                "Patatas (Potato)",
                "Sibuyas (Red Onion)",
                "Bawang (Garlic)",
                "Luya (Ginger)"
                    });
                    break;

                case "Grains":
                    suggestions.AddRange(new string[]
                    {
                "Palay (Well-Milled Rice)",
                "Mais (Yellow Corn)",
                "Mais (White Corn)",
                "Monggo (Mung Beans)",
                "Mani (Peanuts)"
                    });
                    break;
            }

            txtVariety.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtVariety.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtVariety.AutoCompleteCustomSource = suggestions;
        }
    }
}