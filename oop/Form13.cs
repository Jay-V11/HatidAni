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
            this.FormClosed += ShopForm_FormClosed;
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

            // Fix #1: Allow opening Cart even when empty
            button1.Click -= button3_Click;
            button1.Click += OpenCartOrCheckout;

            // Fix #5: Properly sized Purchase History button aligned with CHECKOUT ->
            if (!this.Controls.ContainsKey("btnPurchaseHistory"))
            {
                Button btnHistory = new Button
                {
                    Name = "btnPurchaseHistory",
                    Text = "Purchase History",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    Size = new Size(240, 52),
                    Location = new Point(Math.Max(12, button3.Left - 255), button3.Top),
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
        private void ShopForm_FormClosed(object? ender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Cast<Form>().All(f => !f.Visible))
            {
                Application.Exit();
            }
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
                .Select(b =>
                {
                    int avail = (int)Math.Floor(b.WeightKg);
                    int savedQty = AppDatabase.VendorCart.TryGetValue(b.BatchID, out int q)
                        ? Math.Clamp(q, 0, avail)
                        : 0;

                    return new CropItem
                    {
                        BatchID = b.BatchID,
                        Name = b.Variety,
                        Category = b.Category,
                        QualityGrade = AppDatabase.GetBatchGrade(b.BatchID),
                        PricePerKg = AppDatabase.GetBatchSRP(b.BatchID),
                        AvailableKg = avail,
                        RemainingDays = b.GetRemainingDays(),
                        QuantityKg = savedQty
                    };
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

        private void SyncCartDictionary(CropItem item)
        {
            if (item.QuantityKg > 0)
                AppDatabase.VendorCart[item.BatchID] = item.QuantityKg;
            else
                AppDatabase.VendorCart.Remove(item.BatchID);

            UpdateCartBadge();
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

                // Fix #3: Typable quantity TextBox between - and + buttons
                TextBox txtQty = new TextBox
                {
                    Text = item.QuantityKg.ToString(),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    BackColor = Color.FromArgb(248, 252, 245),
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(82, 172),
                    Size = new Size(56, 28),
                    TextAlign = HorizontalAlignment.Center
                };

                Button btnMinus = new Button
                {
                    Text = "-",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(34, 28),
                    Location = new Point(38, 172),
                    BackColor = Color.FromArgb(245, 245, 245),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnMinus.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

                Button btnPlus = new Button
                {
                    Text = "+",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(34, 28),
                    Location = new Point(148, 172),
                    BackColor = Color.FromArgb(230, 242, 222),
                    ForeColor = Color.FromArgb(33, 66, 30),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnPlus.FlatAppearance.BorderColor = Color.FromArgb(180, 205, 170);

                txtQty.KeyPress += (s, e) =>
                {
                    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                        e.Handled = true;
                };

                txtQty.TextChanged += (s, e) =>
                {
                    if (int.TryParse(txtQty.Text.Trim(), out int typedQty))
                    {
                        if (typedQty < 0) typedQty = 0;
                        if (typedQty > item.AvailableKg)
                        {
                            typedQty = item.AvailableKg;
                            txtQty.Text = typedQty.ToString();
                            txtQty.SelectionStart = txtQty.Text.Length;
                        }
                        item.QuantityKg = typedQty;
                    }
                    else if (string.IsNullOrWhiteSpace(txtQty.Text))
                    {
                        item.QuantityKg = 0;
                    }
                };

                txtQty.Leave += (s, e) =>
                {
                    if (!int.TryParse(txtQty.Text.Trim(), out int typed) || typed < 0)
                        typed = 0;

                    if (typed > item.AvailableKg)
                    {
                        MessageBox.Show($"Maximum available stock for {item.Name} is {item.AvailableKg} kg.",
                            "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        typed = item.AvailableKg;
                    }

                    item.QuantityKg = typed;
                    txtQty.Text = item.QuantityKg.ToString();
                    SyncCartDictionary(item);
                };

                btnPlus.Click += (s, e) =>
                {
                    if (item.QuantityKg < item.AvailableKg)
                    {
                        item.QuantityKg++;
                        txtQty.Text = item.QuantityKg.ToString();
                        SyncCartDictionary(item);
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
                        txtQty.Text = item.QuantityKg.ToString();
                        SyncCartDictionary(item);
                    }
                };

                card.Controls.Add(picVeg);
                card.Controls.Add(lblName);
                card.Controls.Add(lblPrice);
                card.Controls.Add(lblStock);
                card.Controls.Add(btnMinus);
                card.Controls.Add(txtQty);
                card.Controls.Add(btnPlus);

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
            AppDatabase.VendorCart.Clear();
            AppDatabase.CurrentUser = null;
            Form1 homeform = new Form1();
            homeform.Show();
            this.Hide();
        }

        private void OpenCartOrCheckout(object? sender, EventArgs e)
        {
            var selectedItems = _catalog.Where(c => c.QuantityKg > 0).ToList();
            CheckoutForm checkout = new CheckoutForm(selectedItems);
            checkout.Show();
            this.Hide();
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            OpenCartOrCheckout(sender, e);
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