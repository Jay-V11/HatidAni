// ================= FILE: Form14.cs =================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;

namespace HatidAni
{
    public partial class CheckoutForm : Form
    {
        private readonly List<ShopForm.CropItem> _cartItems;
        private readonly CoopRepository _repository = new CoopRepository();
        private const decimal DeliveryFee = 100.00m;

        public CheckoutForm() : this(LoadCartFromDatabase()) { }

        public CheckoutForm(List<ShopForm.CropItem> cartItems)
        {
            InitializeComponent();
            this.FormClosed += CheckoutForm_FormClosed;
            _cartItems = (cartItems != null && cartItems.Count > 0)
                ? cartItems
                : LoadCartFromDatabase();
        }


        private void CheckoutForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Cast<Form>().All(f => !f.Visible))
            {
                Application.Exit();
            }
        }

        private static List<ShopForm.CropItem> LoadCartFromDatabase()
        {
            var items = new List<ShopForm.CropItem>();
            foreach (var kvp in AppDatabase.VendorCart)
            {
                var batch = AppDatabase.Inventory.FirstOrDefault(b =>
                    b.BatchID.Equals(kvp.Key, StringComparison.OrdinalIgnoreCase) &&
                    !b.IsCancelled &&
                    AppDatabase.GetBatchQciStatus(b.BatchID) == "Approved" &&
                    b.WeightKg > 0 &&
                    b.GetRemainingDays() > 0);

                if (batch != null && kvp.Value > 0)
                {
                    int avail = (int)Math.Floor(batch.WeightKg);
                    items.Add(new ShopForm.CropItem
                    {
                        BatchID = batch.BatchID,
                        Name = batch.Variety,
                        Category = batch.Category,
                        QualityGrade = AppDatabase.GetBatchGrade(batch.BatchID),
                        PricePerKg = AppDatabase.GetBatchSRP(batch.BatchID),
                        AvailableKg = avail,
                        RemainingDays = batch.GetRemainingDays(),
                        QuantityKg = Math.Clamp(kvp.Value, 1, avail)
                    });
                }
            }
            return items;
        }

        private Vendor GetActiveVendor()
        {
            if (AppDatabase.CurrentUser is Vendor v) return v;
            var fallback = AppDatabase.Vendors.First();
            AppDatabase.CurrentUser = fallback;
            return fallback;
        }

        private void CheckoutForm_Load(object sender, EventArgs e)
        {
            HideContactAndPaymentTermControls(this);
            ConfigureInteractiveCartGrid();
            PopulateOrderSummary();
            lblHeaderSubtitle.Parent = pictureBox2;
            lblHeaderSubtitle.BackColor = Color.Transparent;
            lblHeaderSubtitle.Location = new Point(880, 28);
            lblHeaderSubtitle.Parent = this;
            lblHeaderSubtitle.Image = null;
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.BackColor = Color.Transparent;
            lblHeaderSubtitle.Text = "Order Summary";
            int titleX = Math.Min(pictureBox2.Right + 20, pnlCard.Right - lblHeaderSubtitle.Width);
            lblHeaderSubtitle.Location = new Point(titleX, 28);
            lblHeaderSubtitle.BringToFront();
        }

        private static void HideContactAndPaymentTermControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RadioButton)
                {
                    c.Visible = false;
                }
                else if (c is Label lbl)
                {
                    string t = lbl.Text.ToLowerInvariant();
                    if (t.Contains("contact") || t.Contains("address") || t.Contains("payment") || t.Contains("gcash") || t.Contains("name"))
                    {
                        lbl.Visible = false;
                    }
                }

                if (c.HasChildren)
                {
                    HideContactAndPaymentTermControls(c);
                }
            }
        }

        // Fix #3: Allow changing quantity (-, +, direct numeric edit) or removing items in Cart
        private void ConfigureInteractiveCartGrid()
        {
            dgvOrderItems.ReadOnly = false;
            colItem.ReadOnly = true;
            colQuantity.ReadOnly = false;
            colUnitPrice.ReadOnly = true;
            colSubtotal.ReadOnly = true;

            if (!dgvOrderItems.Columns.Contains("colDecQty"))
            {
                var btnDec = new DataGridViewButtonColumn
                {
                    Name = "colDecQty",
                    HeaderText = "",
                    Text = "-",
                    UseColumnTextForButtonValue = true,
                    FillWeight = 8
                };
                var btnInc = new DataGridViewButtonColumn
                {
                    Name = "colIncQty",
                    HeaderText = "",
                    Text = "+",
                    UseColumnTextForButtonValue = true,
                    FillWeight = 8
                };
                var btnRem = new DataGridViewButtonColumn
                {
                    Name = "colRemove",
                    HeaderText = "Action",
                    Text = "Remove",
                    UseColumnTextForButtonValue = true,
                    FillWeight = 14
                };

                dgvOrderItems.Columns.Insert(1, btnDec);
                dgvOrderItems.Columns.Insert(3, btnInc);
                dgvOrderItems.Columns.Add(btnRem);
            }

            dgvOrderItems.CellClick -= DgvOrderItems_CellClick;
            dgvOrderItems.CellClick += DgvOrderItems_CellClick;

            dgvOrderItems.CellEndEdit -= DgvOrderItems_CellEndEdit;
            dgvOrderItems.CellEndEdit += DgvOrderItems_CellEndEdit;
        }

        private void DgvOrderItems_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cartItems.Count) return;

            var item = _cartItems[e.RowIndex];
            string colName = dgvOrderItems.Columns[e.ColumnIndex].Name;

            if (colName == "colDecQty")
            {
                if (item.QuantityKg > 1)
                {
                    item.QuantityKg--;
                    AppDatabase.VendorCart[item.BatchID] = item.QuantityKg;
                }
                else
                {
                    _cartItems.RemoveAt(e.RowIndex);
                    AppDatabase.VendorCart.Remove(item.BatchID);
                }
                PopulateOrderSummary();
            }
            else if (colName == "colIncQty")
            {
                if (item.QuantityKg < item.AvailableKg)
                {
                    item.QuantityKg++;
                    AppDatabase.VendorCart[item.BatchID] = item.QuantityKg;
                    PopulateOrderSummary();
                }
                else
                {
                    MessageBox.Show($"Maximum available stock for {item.Name} is {item.AvailableKg} kg.",
                        "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (colName == "colRemove")
            {
                _cartItems.RemoveAt(e.RowIndex);
                AppDatabase.VendorCart.Remove(item.BatchID);
                PopulateOrderSummary();
            }
        }

        private void DgvOrderItems_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cartItems.Count) return;
            if (dgvOrderItems.Columns[e.ColumnIndex].Name != "colQuantity") return;

            var item = _cartItems[e.RowIndex];
            string raw = dgvOrderItems.Rows[e.RowIndex].Cells["colQuantity"].Value?.ToString() ?? "";
            raw = raw.Replace("kg", "", StringComparison.OrdinalIgnoreCase).Trim();

            if (!int.TryParse(raw, out int newQty) || newQty <= 0)
            {
                _cartItems.RemoveAt(e.RowIndex);
                AppDatabase.VendorCart.Remove(item.BatchID);
            }
            else
            {
                if (newQty > item.AvailableKg)
                {
                    MessageBox.Show($"Maximum available stock for {item.Name} is {item.AvailableKg} kg.",
                        "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    newQty = item.AvailableKg;
                }
                item.QuantityKg = newQty;
                AppDatabase.VendorCart[item.BatchID] = newQty;
            }

            if (this.IsHandleCreated)
                this.BeginInvoke(new Action(PopulateOrderSummary));
            else
                PopulateOrderSummary();
        }

        private void PopulateOrderSummary()
        {
            dgvOrderItems.Rows.Clear();
            decimal subtotal = 0m;

            foreach (var item in _cartItems)
            {
                decimal rowTotal = item.PricePerKg * item.QuantityKg;
                subtotal += rowTotal;
                dgvOrderItems.Rows.Add(
                    item.Name,
                    "-",
                    item.QuantityKg.ToString(),
                    "+",
                    $"₱{item.PricePerKg:N2}/kg",
                    $"₱{rowTotal:N2}",
                    "Remove"
                );
            }

            decimal effectiveDelivery = _cartItems.Count > 0 ? DeliveryFee : 0m;
            lblSubtotalValue.Text = $"₱{subtotal:N2}";
            lblDeliveryFeeValue.Text = $"₱{effectiveDelivery:N2}";
            lblGrandTotalValue.Text = $"₱{(subtotal + effectiveDelivery):N2}";
        }

        // Fix #2: Preserves AppDatabase.VendorCart when returning to ShopForm
        private void btnBackToShop_Click(object sender, EventArgs e)
        {
            ShopForm shop = new ShopForm();
            shop.Show();
            this.Close();
        }
           private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            dgvOrderItems.EndEdit();
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Return to the shop to select crops first.", "No Items",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Vendor vendor = GetActiveVendor();
            string lastOrderId = string.Empty;

            for (int i = 0; i < _cartItems.Count; i++)
            {
                var item = _cartItems[i];
                decimal itemSubtotal = Math.Round(item.PricePerKg * item.QuantityKg, 2);
                decimal appliedDelivery = (i == 0) ? DeliveryFee : 0m;

                var preOrder = new VendorPreOrder
                {
                    VendorUsername = vendor.Username,
                    StallName = vendor.StallName,
                    RequestedCrop = item.Name,
                    RequestedWeight = item.QuantityKg,
                    UnitPrice = item.PricePerKg,
                    TotalAmount = itemSubtotal + appliedDelivery,
                    PaymentTerm = "COD",
                    DateOrdered = DateTime.Now,
                    Eta = DateTime.Now.AddDays(1),
                    OrderStatus = "Pending",
                    PaymentStatus = "COD - On Delivery"
                };

                _repository.SaveVendorOrder(preOrder);
                lastOrderId = preOrder.OrderID;
            }

            AppDatabase.VendorCart.Clear();

            MessageBox.Show(
                $"Pre-order confirmed for {vendor.StallName} (Cash on Delivery)!\n" +
                "Your order is now reflected on the Admin Dashboard for Dispatch Allocation.",
                "Order Submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DeliveryTrackerForm tracker = new DeliveryTrackerForm(lastOrderId, vendor.Name, vendor.MarketLocation, vendor.ContactNo, "COD");
            tracker.Show();
            this.Close();
        }

        private void lblBrandTitle_Click(object sender, EventArgs e) { }
        private void lblHeaderSubtitle_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click_1(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}