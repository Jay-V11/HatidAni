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
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal PricePerKg { get; set; }
            public int QuantityKg { get; set; }
        }

        private List<CropItem> _catalog = new List<CropItem>();

        public ShopForm()
        {
            InitializeComponent();
            InitializeCatalogData();
        }

        private Vendor GetActiveVendor()
        {
            return AppDatabase.CurrentUser as Vendor
                ?? AppDatabase.Vendors.OfType<Vendor>().FirstOrDefault(v => v.IsActiveMember)
                ?? new Vendor { UserID = "V-GUEST", Name = "Guest Vendor", MarketLocation = "Metro Manila", ContactNo = "09000000000" };
        }

        private void ShopForm_Load(object sender, EventArgs e)
        {
            var vendor = GetActiveVendor();
            label8.Text = vendor.GetRoleTitle().ToUpper();
            label9.Text = vendor.Name.ToUpper();
            RenderScrollableCards();
        }

        private void InitializeCatalogData()
        {
            _catalog = new List<CropItem>
            {

                new CropItem { Name = "Water Spinach (Kangkong)", Category = "Leafy Greens", PricePerKg = 45.00m },
                new CropItem { Name = "Sweet Kamote Leaves (Kamotetops)", Category = "Leafy Greens", PricePerKg = 40.00m },
                new CropItem { Name = "Eggplant (Talong)", Category = "Fruit-Vegetables", PricePerKg = 75.00m },
                new CropItem { Name = "Tomato (Kamatis)", Category = "Fruit-Vegetables", PricePerKg = 80.00m },
                new CropItem { Name = "Yard-Long Beans (Sitaw)", Category = "Pods & Legumes", PricePerKg = 70.00m },
                new CropItem { Name = "Lima Bean (Patani)", Category = "Pods & Legumes", PricePerKg = 95.00m },
                new CropItem { Name = "Squash (Kalabasa)", Category = "Gourds & Squashes", PricePerKg = 50.00m },
                new CropItem { Name = "Cucumber (Pipino)", Category = "Gourds & Squashes", PricePerKg = 60.00m },


                new CropItem { Name = "Moringa (Malunggay)", Category = "Leafy Greens", PricePerKg = 55.00m },
                new CropItem { Name = "Jute Mallow (Saluyot)", Category = "Leafy Greens", PricePerKg = 50.00m },
                new CropItem { Name = "Onions (Sibuyas)", Category = "Fruit-Vegetables", PricePerKg = 120.00m },
                new CropItem { Name = "Garlic (Bawang)", Category = "Fruit-Vegetables", PricePerKg = 140.00m },
                new CropItem { Name = "Lady's Finger (Okra)", Category = "Pods & Legumes", PricePerKg = 65.00m },
                new CropItem { Name = "Mung Beans (Monggo)", Category = "Pods & Legumes", PricePerKg = 90.00m },
                new CropItem { Name = "Bitter Melon (Ampalaya)", Category = "Gourds & Squashes", PricePerKg = 85.00m },
                new CropItem { Name = "Loofah (Patola)", Category = "Gourds & Squashes", PricePerKg = 65.00m },


                new CropItem { Name = "Chinese Cabbage (Pechay)", Category = "Leafy Greens", PricePerKg = 60.00m },
                new CropItem { Name = "Leaf Mustard (Mustasa)", Category = "Leafy Greens", PricePerKg = 55.00m },
                new CropItem { Name = "Sweet Potato (Kamote)", Category = "Fruit-Vegetables", PricePerKg = 50.00m },
                new CropItem { Name = "Ginger (Luya)", Category = "Fruit-Vegetables", PricePerKg = 110.00m },
                new CropItem { Name = "Winged Bean (Sigarilyas)", Category = "Pods & Legumes", PricePerKg = 75.00m },
                new CropItem { Name = "Snap Beans (Baguio Beans)", Category = "Pods & Legumes", PricePerKg = 85.00m },
                new CropItem { Name = "Chayote (Sayote)", Category = "Gourds & Squashes", PricePerKg = 45.00m },
                new CropItem { Name = "Winter Melon (Kundol)", Category = "Gourds & Squashes", PricePerKg = 55.00m },


                new CropItem { Name = "Malabar Spinach (Alugbati)", Category = "Leafy Greens", PricePerKg = 50.00m },
                new CropItem { Name = "Lettuce (Letsugas)", Category = "Leafy Greens", PricePerKg = 95.00m },
                new CropItem { Name = "Radish (Labanos)", Category = "Fruit-Vegetables", PricePerKg = 65.00m },
                new CropItem { Name = "Carrots (Karot)", Category = "Fruit-Vegetables", PricePerKg = 85.00m },
                new CropItem { Name = "Hyacinth Bean (Bataw)", Category = "Pods & Legumes", PricePerKg = 70.00m },
                new CropItem { Name = "Snow Peas (Sitsaro)", Category = "Pods & Legumes", PricePerKg = 130.00m },
                new CropItem { Name = "Bottle Gourd (Upo)", Category = "Gourds & Squashes", PricePerKg = 50.00m },
                new CropItem { Name = "Zucchini", Category = "Gourds & Squashes", PricePerKg = 90.00m },

                // Row 5
                new CropItem { Name = "Spinach (Espinaka)", Category = "Leafy Greens", PricePerKg = 80.00m },
                new CropItem { Name = "Cabbage (Repolyo)", Category = "Leafy Greens", PricePerKg = 65.00m },
                new CropItem { Name = "Bell Pepper (Siling Pula)", Category = "Fruit-Vegetables", PricePerKg = 150.00m },
                new CropItem { Name = "Chili Pepper (Siling Labuyo)", Category = "Fruit-Vegetables", PricePerKg = 180.00m },
                new CropItem { Name = "Pigeon Pea (Kadyos)", Category = "Pods & Legumes", PricePerKg = 95.00m },
                new CropItem { Name = "Soybeans (Utaw)", Category = "Pods & Legumes", PricePerKg = 85.00m },
                new CropItem { Name = "Spaghetti Squash", Category = "Gourds & Squashes", PricePerKg = 75.00m },
                new CropItem { Name = "Butternut Squash", Category = "Gourds & Squashes", PricePerKg = 80.00m }
            };
        }

        private Image LoadVegetableImage(string fullCropName)
        {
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
        }

        private void RenderScrollableCards()
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();

            flowLayoutPanel1.MouseEnter += (s, e) => flowLayoutPanel1.Focus();

            foreach (var item in _catalog)
            {
                Image vegImg = LoadVegetableImage(item.Name);

                Panel card = new Panel
                {
                    Width = 212,
                    Height = 198,
                    BackColor = Color.FromArgb(248, 255, 255, 255),
                    Margin = new Padding(6)
                };

                PictureBox picVeg = new PictureBox
                {
                    Size = new Size(176, 94),
                    Location = new Point(18, 8),
                    BackColor = vegImg == null ? Color.FromArgb(242, 247, 238) : Color.White,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = vegImg
                };

                Label lblName = new Label
                {
                    Text = item.Name,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 45, 28),
                    Location = new Point(6, 106),
                    Size = new Size(200, 22),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lblPrice = new Label
                {
                    Text = $"₱{item.PricePerKg:N2}/kg",
                    Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(65, 95, 58),
                    Location = new Point(6, 128),
                    Size = new Size(200, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lblQty = new Label
                {
                    Text = item.QuantityKg.ToString(),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    Location = new Point(81, 156),
                    Size = new Size(50, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Button btnPlus = new Button
                {
                    Text = "+",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(34, 28),
                    Location = new Point(34, 156),
                    BackColor = Color.FromArgb(230, 242, 222),
                    ForeColor = Color.FromArgb(33, 66, 30),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnPlus.FlatAppearance.BorderColor = Color.FromArgb(180, 205, 170);

                Button btnMinus = new Button
                {
                    Text = "−",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(34, 28),
                    Location = new Point(144, 156),
                    BackColor = Color.FromArgb(245, 245, 245),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnMinus.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

                btnPlus.Click += (s, e) =>
                {
                    item.QuantityKg++;
                    lblQty.Text = item.QuantityKg.ToString();
                    UpdateCartBadge();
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
            CheckoutForm checkout = new CheckoutForm(selectedItems);
            checkout.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            VendorProfileForm vendorprofile = new VendorProfileForm();
            vendorprofile.Show();
            this.Hide();
            
              
            }
        }
    }
