// ================= FILE: Form13.cs =================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class ShopForm : Form
    {
        public class CropItem
        {
            public string BatchID { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public string QualityGrade { get; set; } = string.Empty;
            public decimal PricePerKg { get; set; }
            public int AvailableKg { get; set; }
            public int RemainingDays { get; set; }
            public int QuantityKg { get; set; }
        }

        private List<CropItem> _catalog = new List<CropItem>();
        private string _activeCategoryFilter = "All";

        public ShopForm()
        {
            InitializeComponent();
            LoadApprovedInventoryCatalog();
            ConfigureTopLabels();
        }

        private Vendor GetActiveVendor()
        {
            if (AppDatabase.CurrentUser is Vendor v) return v;
            var fallback = AppDatabase.Vendors.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void ShopForm_Load(object sender, EventArgs e)
        {
            Vendor vendor = GetActiveVendor();
            label8.Text = $"@{vendor.Username}";
            label9.Text = vendor.Name.ToUpperInvariant();

            // Revision #26: Add Purchase History button directly on Vendor Shop view
            if (!this.Controls.ContainsKey("btnPurchaseHistory"))
            {
                Button btnHistory = new Button
                {
                    Name = "btnPurchaseHistory",
                    Text = "Purchase History",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Size = new Size(145, 34),
                    Location = new Point(Math.Max(12, button3.Left - 155), button3.Top),
                    BackColor = Color.FromArgb(38, 70, 49),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnHistory.FlatAppearance.BorderSize = 0;
                btnHistory.Click += (s, args) =>
                {
                    DeliveryTrackerForm tracker = new DeliveryTrackerForm();
                    tracker.Show();
                    this.Hide();
                };
                button3.Parent?.Controls.Add(btnHistory);
                btnHistory.BringToFront();
            }

            RenderScrollableCards();
            UpdateTopLabels();
        }

        private void ConfigureTopLabels()
        {
            label4.Cursor = Cursors.Hand;
            label5.Cursor = Cursors.Hand;
            label6.Cursor = Cursors.Hand;
            label7.Cursor = Cursors.Hand;

            label4.Click += (s, e) => SetCategoryFilter("All");
            label5.Click += (s, e) => SetCategoryFilter("Perishables");
            label6.Click += (s, e) => SetCategoryFilter("Root Crops");
            label7.Click += (s, e) => SetCategoryFilter("Grains");

            UpdateTopLabels();
        }

        private void SetCategoryFilter(string category)
        {
            _activeCategoryFilter = category;
            RenderScrollableCards();
            UpdateTopLabels();
        }

        private void UpdateTopLabels()
        {
            label4.Text = "All";
            label5.Text = "Perishables";
            label6.Text = "Root Crops";
            label7.Text = "Grains";
            label3.Text = _catalog.Count(c => c.QuantityKg > 0).ToString();

            Font baseFont = new Font("Segoe UI", 14F, FontStyle.Regular);
            Font activeFont = new Font("Segoe UI", 14F, FontStyle.Bold);

            label4.Font = _activeCategoryFilter == "All" ? activeFont : baseFont;
            label5.Font = _activeCategoryFilter == "Perishables" ? activeFont : baseFont;
            label6.Font = _activeCategoryFilter == "Root Crops" ? activeFont : baseFont;
            label7.Font = _activeCategoryFilter == "Grains" ? activeFont : baseFont;

            label4.ForeColor = _activeCategoryFilter == "All" ? Color.FromArgb(27, 67, 44) : Color.FromArgb(65, 95, 58);
            label5.ForeColor = _activeCategoryFilter == "Perishables" ? Color.FromArgb(27, 67, 44) : Color.FromArgb(65, 95, 58);
            label6.ForeColor = _activeCategoryFilter == "Root Crops" ? Color.FromArgb(27, 67, 44) : Color.FromArgb(65, 95, 58);
            label7.ForeColor = _activeCategoryFilter == "Grains" ? Color.FromArgb(27, 67, 44) : Color.FromArgb(65, 95, 58);
        }

        private void LoadApprovedInventoryCatalog()
        {
            _catalog = AppDatabase.Inventory
                .Where(b => !b.IsCancelled && AppDatabase.GetBatchQciStatus(b.BatchID) == "Approved" && b.WeightKg > 0 && b.GetRemainingDays() > 0)
                .Select(b => new CropItem
                {
                    BatchID = b.BatchID,
                    Name = b.Variety,
                    Category = b.Category,
                    QualityGrade = AppDatabase.GetBatchGrade(b.BatchID),
                    PricePerKg = AppDatabase.GetBatchSRP(b.BatchID),
                    AvailableKg = (int)Math.Floor(b.WeightKg),
                    RemainingDays = b.GetRemainingDays(),
                    QuantityKg = 0
                })
                .ToList();
        }

        private Image? LoadVegetableImage(string fullCropName)
        {
            string folder = Path.Combine(Application.StartupPath, "Vegetables");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string englishName = fullCropName.Split('(')[0].Trim();
            string tagalogName = "";
            if (fullCropName.Contains("(") && fullCropName.Contains(")"))
            {
                int start = fullCropName.IndexOf('(') + 1;
                int length = fullCropName.IndexOf(')') - start;
                tagalogName = fullCropName.Substring(start, length).Trim();
            }

            string[] searchNames = { englishName, tagalogName, fullCropName };
            string[] extensions = { ".png", ".jpg", ".jpeg" };

            foreach (string name in searchNames)
            {
                if (string.IsNullOrEmpty(name)) continue;
                foreach (string ext in extensions)
                {
                    string filePath = Path.Combine(folder, name + ext);
                    if (File.Exists(filePath))
                    {
                        byte[] bytes = File.ReadAllBytes(filePath);
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            return Image.FromStream(ms);
                        }
                    }
                }
            }
            return null;
        }

        private void RenderScrollableCards()
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.MouseEnter += (s, e) => flowLayoutPanel1.Focus();

            string[] categoryOrder = { "Perishables", "Root Crops", "Grains" };
            var itemsToRender = _catalog
                .Where(c => _activeCategoryFilter == "All" ||
                            c.Category.Equals(_activeCategoryFilter, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => Array.IndexOf(categoryOrder, c.Category) >= 0
                    ? Array.IndexOf(categoryOrder, c.Category)
                    : int.MaxValue);

            foreach (var item in itemsToRender)
            {
                Image? vegImg = LoadVegetableImage(item.Name);

                Panel card = new Panel
                {
                    Width = 220,
                    Height = 224,
                    BackColor = Color.FromArgb(248, 255, 255, 255),
                    Margin = new Padding(6)
                };

                PictureBox picVeg = new PictureBox
                {
                    Size = new Size(184, 86),
                    Location = new Point(18, 8),
                    BackColor = vegImg == null ? Color.FromArgb(242, 247, 238) : Color.White,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = vegImg
                };

                Label lblName = new Label
                {
                    Text = $"{item.Name} ({item.QualityGrade})",
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 45, 28),
                    Location = new Point(6, 98),
                    Size = new Size(208, 22),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Revision #8: Show Remaining Days on Vendor product cards
                Label lblPrice = new Label
                {
                    Text = $"₱{item.PricePerKg:N2}/kg | {item.RemainingDays} days left",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(65, 95, 58),
                    Location = new Point(6, 122),
                    Size = new Size(208, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lblStock = new Label
                {
                    Text = $"Available: {item.AvailableKg} kg",
                    Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    Location = new Point(6, 142),
                    Size = new Size(208, 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lblQty = new Label
                {
                    Text = item.QuantityKg.ToString(),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    Location = new Point(85, 172),
                    Size = new Size(50, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Button btnPlus = new Button
                {
                    Text = "+",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(34, 28),
                    Location = new Point(38, 172),
                    BackColor = Color.FromArgb(230, 242, 222),
                    ForeColor = Color.FromArgb(33, 66, 30),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnPlus.FlatAppearance.BorderColor = Color.FromArgb(180, 205, 170);

                Button btnMinus = new Button
                {
                    Text = "-",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(34, 28),
                    Location = new Point(148, 172),
                    BackColor = Color.FromArgb(245, 245, 245),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnMinus.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

                btnPlus.Click += (s, e) =>
                {
                    if (item.QuantityKg < item.AvailableKg)
                    {
                        item.QuantityKg++;
                        lblQty.Text = item.QuantityKg.ToString();
                        UpdateCartBadge();
                    }
                    else
                    {
                        MessageBox.Show($"Maximum available stock for {item.Name} is {item.AvailableKg} kg.",
                            "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                };

                btnMinus.Click += (s, e) =>
                {
                    if (item.QuantityKg > 0)
                    {
                        item.QuantityKg--;
                        lblQty.Text = item.QuantityKg.ToString();
                        UpdateCartBadge();
                    }
                };

                card.Controls.Add(picVeg);
                card.Controls.Add(lblName);
                card.Controls.Add(lblPrice);
                card.Controls.Add(lblStock);
                card.Controls.Add(btnPlus);
                card.Controls.Add(lblQty);
                card.Controls.Add(btnMinus);

                flowLayoutPanel1.Controls.Add(card);
            }

            flowLayoutPanel1.ResumeLayout();
        }

        private void UpdateCartBadge()
        {
            label3.Text = _catalog.Count(c => c.QuantityKg > 0).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 homeform = new Form1();
            homeform.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var selectedItems = _catalog.Where(c => c.QuantityKg > 0).ToList();
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Please add at least 1 kg of produce to your cart before checking out.",
                    "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CheckoutForm checkout = new CheckoutForm(selectedItems);
            checkout.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            VendorProfileForm vendorprofile = new VendorProfileForm();
            vendorprofile.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
    }
}