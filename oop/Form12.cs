using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using HatidAni;

namespace WinFormsApp1
{
    public partial class Form12 : Form
    {
        private readonly CoopRepository _repository;
        private readonly QCIController _qciController;
        private readonly DispatchMatching _dispatchMatching;

        private readonly Admin _activeAdmin;
        private readonly string currentAdminId;

        private readonly Color BrandDarkGreen = Color.FromArgb(38, 70, 49);
        private readonly Color BrandMidGreen = Color.FromArgb(46, 125, 50);
        private readonly Color BrandMintTint = Color.FromArgb(244, 250, 241);
        private readonly Color BrandSoftBorder = Color.FromArgb(212, 226, 210);

        private Label lblKpiDispatch;
        private Label lblKpiQci;

        // Programmatic Tab 4 Controls (Admin-Only Active Member Management)
        private TabPage tabPageMembers;
        private Label lblKpiMembers;
        private ComboBox cmbMemberRoleFilter;
        private DataGridView dgvMembers;
        private Button btnRemoveInactiveMember;
        private Button btnPurgeAllInactive;
        private int _totalRemovedCount = 0;

        public Form12()
        {
            InitializeComponent();

            _repository = new CoopRepository();
            _qciController = new QCIController(_repository);
            _dispatchMatching = new DispatchMatching(_repository);

            _activeAdmin = AppDatabase.CurrentUser as Admin ?? (Admin)AppDatabase.Admins[0];
            currentAdminId = _activeAdmin.AdminId;

            // Guard against WinForms Designer default Maximum = 100 on NumericUpDown
            if (numericUpDown1 != null)
            {
                numericUpDown1.Minimum = 0;
                numericUpDown1.Maximum = 100000;
            }
            if (numericUpDown2 != null)
            {
                numericUpDown2.Minimum = 1;
                numericUpDown2.Maximum = 100;
            }

            BuildAdminMemberManagementTab();
            ApplyCustomThemeAndDesigns();

            if (comboBox4 != null && comboBox4.Items.Count > 0) comboBox4.SelectedIndex = 0;
            if (comboBox5 != null && comboBox5.Items.Count > 0) comboBox5.SelectedIndex = 0;

            // Purge any pre-existing inactive members on dashboard load
            _totalRemovedCount += _repository.RemoveInactiveMembers();
            RefreshAllViews();

            if (button1 != null) button1.Click += btnRunMatch_Click;
            if (button2 != null) button2.Click += (s, e) => { if (numericUpDown1 != null) numericUpDown1.Value = 0; };
            if (button3 != null) button3.Click += (s, e) => HandleQCIInspection(true);
            if (button4 != null) button4.Click += (s, e) => HandleQCIInspection(false);
            if (button5 != null) button5.Click += Button5_Click;
            if (comboBox5 != null) comboBox5.SelectedIndexChanged += (s, e) => RefreshPayoutGrid();
        }

        private void BuildAdminMemberManagementTab()
        {
            if (tabControl1 == null) return;

            tabPageMembers = new TabPage("Member Directory")
            {
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            lblKpiMembers = CreateKpiBanner(tabPageMembers, "ACTIVE MEMBERS: calculating...");

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White,
                Padding = new Padding(8, 10, 8, 10)
            };

            Label lblFilter = new Label
            {
                Text = "Filter Role:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = BrandDarkGreen,
                Location = new Point(10, 17)
            };

            cmbMemberRoleFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(100, 13),
                Width = 170
            };
            cmbMemberRoleFilter.Items.AddRange(new object[] { "All Members", "Farmers", "Vendors" });
            cmbMemberRoleFilter.SelectedIndex = 0;
            cmbMemberRoleFilter.SelectedIndexChanged += (s, e) => RefreshMemberGrid();

            btnRemoveInactiveMember = new Button
            {
                Text = "Deactivate && Remove Selected Member",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(290, 10),
                Size = new Size(275, 34)
            };
            StyleActionButton(btnRemoveInactiveMember, Color.FromArgb(198, 40, 40), Color.White);
            btnRemoveInactiveMember.Click += BtnRemoveInactiveMember_Click;

            btnPurgeAllInactive = new Button
            {
                Text = "Purge All Inactive",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(575, 10),
                Size = new Size(165, 34)
            };
            StyleActionButton(btnPurgeAllInactive, BrandMidGreen, Color.White);
            btnPurgeAllInactive.Click += (s, e) =>
            {
                int purged = _repository.RemoveInactiveMembers();
                _totalRemovedCount += purged;
                RefreshAllViews();
                MessageBox.Show($"Cleanup complete. {purged} inactive account(s) removed.", "Inactive Purge", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            topBar.Controls.Add(lblFilter);
            topBar.Controls.Add(cmbMemberRoleFilter);
            topBar.Controls.Add(btnRemoveInactiveMember);
            topBar.Controls.Add(btnPurgeAllInactive);

            dgvMembers = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            dgvMembers.CellFormatting += Grid_CellFormatting;

            tabPageMembers.Controls.Add(dgvMembers);
            tabPageMembers.Controls.Add(topBar);
            topBar.SendToBack();
            lblKpiMembers.Parent.SendToBack();

            tabControl1.TabPages.Add(tabPageMembers);
        }

        private void BtnRemoveInactiveMember_Click(object sender, EventArgs e)
        {
            if (dgvMembers?.CurrentRow == null || dgvMembers.CurrentRow.Cells["Member_ID"]?.Value == null)
            {
                MessageBox.Show("Please select a Farmer or Vendor row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string memberId = dgvMembers.CurrentRow.Cells["Member_ID"].Value.ToString();
            string memberName = dgvMembers.CurrentRow.Cells["Full_Name"]?.Value?.ToString() ?? memberId;

            UserAccount target = AppDatabase.Farmers.FirstOrDefault(f => f.UserID == memberId)
                              ?? AppDatabase.Vendors.FirstOrDefault(v => v.UserID == memberId);

            if (target == null)
            {
                RefreshMemberGrid();
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Mark '{memberName}' ({memberId}) as INACTIVE?\n\nPer cooperative policy, all inactive members are immediately removed from the active directory.",
                "Confirm Deactivation & Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                // 1. Admin-exclusive encapsulation call
                _activeAdmin.ManageMemberStatus(target, false);

                // 2. Immediate removal of all inactive members
                int removed = _repository.RemoveInactiveMembers();
                _totalRemovedCount += removed;

                RefreshAllViews();
                MessageBox.Show($"Member {memberName} ({memberId}) was marked inactive and removed from the system.",
                    "Member Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Action Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyCustomThemeAndDesigns()
        {
            this.DoubleBuffered = true;
            if (panel1 != null)
            {
                panel1.BackColor = Color.FromArgb(253, 245, 230);
                panel1.Height = 80;

                panel1.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    using (SolidBrush barBrush = new SolidBrush(BrandDarkGreen))
                        g.FillRectangle(barBrush, 0, panel1.Height - 4, panel1.Width, 4);

                    Rectangle badgeRect = new Rectangle(Math.Max(10, panel1.Width - 280), 22, 250, 34);
                    using (SolidBrush pillBg = new SolidBrush(BrandMintTint))
                    using (Pen pillBorder = new Pen(BrandMidGreen, 1.5f))
                    using (Font badgeFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                    using (SolidBrush badgeText = new SolidBrush(BrandDarkGreen))
                    {
                        g.FillRectangle(pillBg, badgeRect);
                        g.DrawRectangle(pillBorder, badgeRect);
                        g.DrawString($"ADMIN SESSION: {currentAdminId}", badgeFont, badgeText, new PointF(badgeRect.X + 14, badgeRect.Y + 8));
                    }
                };
                panel1.Resize += (s, e) => panel1.Invalidate();
            }

            if (tabControl1 != null)
            {
                tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
                tabControl1.ItemSize = new Size(195, 42);
                tabControl1.SizeMode = TabSizeMode.Fixed;
                tabControl1.DrawItem += (s, e) =>
                {
                    if (e.Index < 0 || e.Index >= tabControl1.TabPages.Count) return;
                    TabPage page = tabControl1.TabPages[e.Index];
                    bool isSelected = (e.Index == tabControl1.SelectedIndex);

                    Color bg = isSelected ? BrandDarkGreen : Color.FromArgb(236, 244, 234);
                    Color fg = isSelected ? Color.White : BrandDarkGreen;

                    using (SolidBrush brush = new SolidBrush(bg))
                        e.Graphics.FillRectangle(brush, e.Bounds);

                    TextRenderer.DrawText(
                        e.Graphics,
                        page.Text,
                        new Font("Segoe UI", 10F, isSelected ? FontStyle.Bold : FontStyle.Regular),
                        e.Bounds,
                        fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                    );
                };
            }

            if (tabPage1 != null) lblKpiDispatch = CreateKpiBanner(tabPage1, "APPROVED STOCK READY FOR DISPATCH: calculating...");
            if (tabPage2 != null) lblKpiQci = CreateKpiBanner(tabPage2, "PENDING QUALITY INSPECTIONS: calculating...");

            if (groupBox1 != null) StyleContainerCard(groupBox1);
            if (groupBox2 != null) StyleContainerCard(groupBox2);
            if (panel2 != null)
            {
                panel2.BackColor = BrandMintTint;
                panel2.BorderStyle = BorderStyle.FixedSingle;
            }

            if (button1 != null) StyleActionButton(button1, BrandMidGreen, Color.White);
            if (button2 != null) StyleActionButton(button2, Color.FromArgb(230, 235, 230), BrandDarkGreen);
            if (button3 != null) StyleActionButton(button3, BrandMidGreen, Color.White);
            if (button4 != null) StyleActionButton(button4, Color.FromArgb(198, 40, 40), Color.White);
            if (button5 != null) StyleActionButton(button5, BrandMidGreen, Color.White);

            if (dataGridView1 != null) dataGridView1.CellFormatting += Grid_CellFormatting;
            if (dataGridView2 != null) dataGridView2.CellFormatting += Grid_CellFormatting;
            if (dataGridView3 != null) dataGridView3.CellFormatting += Grid_CellFormatting;
        }

        private Label CreateKpiBanner(TabPage parentTab, string initialText)
        {
            Panel banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = BrandMintTint,
                Padding = new Padding(15, 0, 15, 0)
            };
            banner.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BrandSoftBorder, 1))
                    e.Graphics.DrawRectangle(p, 0, 0, banner.Width - 1, banner.Height - 1);
            };

            Label lbl = new Label
            {
                Text = initialText,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = BrandDarkGreen,
                TextAlign = ContentAlignment.MiddleLeft
            };
            banner.Controls.Add(lbl);
            parentTab.Controls.Add(banner);
            banner.SendToBack();
            return lbl;
        }

        private void StyleContainerCard(GroupBox gb)
        {
            gb.BackColor = Color.FromArgb(251, 253, 250);
            gb.ForeColor = BrandDarkGreen;
        }

        private void StyleActionButton(Button btn, Color normalBg, Color textColor)
        {
            btn.BackColor = normalBg;
            btn.ForeColor = textColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            Color hoverBg = ControlPaint.Dark(normalBg, 0.08f);
            btn.MouseEnter += (s, e) => btn.BackColor = hoverBg;
            btn.MouseLeave += (s, e) => btn.BackColor = normalBg;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            string val = e.Value.ToString();

            if (val == "Paid" || val == "Approved" || val == "Grade A" || val == "Active")
            {
                e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
                e.CellStyle.BackColor = Color.FromArgb(232, 245, 233);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            else if (val == "Pending" || val == "Grade B")
            {
                e.CellStyle.ForeColor = Color.FromArgb(230, 81, 0);
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 224);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            else if (val == "Rejected" || val == "Inactive")
            {
                e.CellStyle.ForeColor = Color.FromArgb(183, 28, 28);
                e.CellStyle.BackColor = Color.FromArgb(255, 235, 238);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

        public void RefreshAllViews()
        {
            if (textBox1 != null) textBox1.Text = $"ALC-{(AppDatabase.DispatchHistory.Count + 1):D3}";

            if (comboBox1 != null)
            {
                comboBox1.Items.Clear();
                var activeOrders = AppDatabase.VendorOrders.Where(o => o.OrderStatus == "Pending").ToList();
                foreach (var o in activeOrders)
                    comboBox1.Items.Add($"{o.OrderID} | {o.StallName} ({o.RequestedCrop}: {o.RequestedWeight}kg)");
                if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;

                if (comboBox2 != null)
                {
                    comboBox2.Items.Clear();
                    var approvedBatches = AppDatabase.Inventory
                        .Where(b => b.QciStatus == "Approved" && b.WeightKg > 0)
                        .OrderBy(b => b.GetRemainingDays())
                        .ToList();

                    decimal totalApprovedKg = 0m;
                    foreach (var b in approvedBatches)
                    {
                        comboBox2.Items.Add($"{b.BatchID} | {b.CropType} ({b.WeightKg}kg | {b.QualityGrade} | {b.GetRemainingDays()}d left)");
                        totalApprovedKg += b.WeightKg;
                    }
                    if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;

                    if (lblKpiDispatch != null)
                        lblKpiDispatch.Text = $"  APPROVED STOCK AVAILABLE: {totalApprovedKg:N2} kg   |   PENDING VENDOR PREORDERS: {activeOrders.Count}   |   TOTAL DISPATCHES: {AppDatabase.DispatchHistory.Count}";
                }
            }

            if (dataGridView1 != null)
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = AppDatabase.DispatchHistory.Select(d => new
                {
                    Allocation_ID = d.AllocationId,
                    Inventory_ID = d.InventoryId,
                    Order_ID = d.OrderId,
                    Admin_ID = d.AdminId,
                    Allocated_Kg = $"{d.AllocatedWeightKg:N2} kg"
                }).ToList();
                StyleGrid(dataGridView1);
            }

            if (textBox2 != null) textBox2.Text = $"QCI-{(AppDatabase.QCIHistory.Count + 1):D3}";

            if (comboBox3 != null)
            {
                comboBox3.Items.Clear();
                var pendingBatches = AppDatabase.Inventory.Where(b => b.QciStatus == "Pending").ToList();
                foreach (var b in pendingBatches)
                    comboBox3.Items.Add($"{b.BatchID} | {b.CropType} ({b.WeightKg}kg by {b.FarmerName})");
                if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;

                if (lblKpiQci != null)
                    lblKpiQci.Text = $"  BATCHES AWAITING QCI: {pendingBatches.Count}   |   COMPLETED INSPECTIONS: {AppDatabase.QCIHistory.Count}";
            }

            if (dataGridView2 != null)
            {
                dataGridView2.DataSource = null;
                dataGridView2.DataSource = AppDatabase.QCIHistory.Select(q => new
                {
                    Inspection_ID = q.InspectionId,
                    Inventory_ID = q.InventoryId,
                    Inspector_ID = q.AdminId,
                    Visual_Score = q.VisualScore,
                    Assigned_Grade = q.AssignedGrade
                }).ToList();
                StyleGrid(dataGridView2);
            }

            RefreshPayoutGrid();
            RefreshMemberGrid();
        }

        private void RefreshMemberGrid()
        {
            if (dgvMembers == null) return;

            string filter = cmbMemberRoleFilter?.SelectedItem?.ToString() ?? "All Members";
            var activeMembers = new List<UserAccount>();

            if (filter == "All Members" || filter == "Farmers")
                activeMembers.AddRange(AppDatabase.Farmers.Where(f => f.IsActiveMember));

            if (filter == "All Members" || filter == "Vendors")
                activeMembers.AddRange(AppDatabase.Vendors.Where(v => v.IsActiveMember));

            dgvMembers.DataSource = null;
            dgvMembers.DataSource = activeMembers.Select(m => new
            {
                Member_ID = m.UserID,
                Role = m.GetRoleTitle(),
                Full_Name = m.Name,
                Business_Or_Farm = m is Farmer f ? f.FarmName : (m is Vendor v ? v.StallName : "HQ"),
                Contact_No = m.ContactNo,
                Status = m.IsActiveMember ? "Active" : "Inactive"
            }).ToList();
            StyleGrid(dgvMembers);

            if (lblKpiMembers != null)
            {
                int activeFarmers = AppDatabase.Farmers.Count(f => f.IsActiveMember);
                int activeVendors = AppDatabase.Vendors.Count(v => v.IsActiveMember);
                lblKpiMembers.Text = $"  ACTIVE FARMERS: {activeFarmers}   |   ACTIVE VENDORS: {activeVendors}   |   INACTIVE MEMBERS REMOVED: {_totalRemovedCount}";
            }
        }

        private void btnRunMatch_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1?.SelectedItem == null || comboBox2?.SelectedItem == null)
                {
                    MessageBox.Show("Select both a Vendor Preorder and a QCI-Approved Inventory batch.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string orderId = comboBox1.SelectedItem.ToString().Split('|')[0].Trim();
                string invId = comboBox2.SelectedItem.ToString().Split('|')[0].Trim();

                var order = AppDatabase.VendorOrders.FirstOrDefault(o => o.OrderID == orderId);
                var batch = AppDatabase.Inventory.FirstOrDefault(b => b.BatchID == invId);

                bool success = _dispatchMatching.ProcessDispatch(batch, order, currentAdminId, numericUpDown1.Value);

                if (success)
                {
                    numericUpDown1.Value = 0;
                    RefreshAllViews();
                    MessageBox.Show(
                        $"Dispatch Allocation {_dispatchMatching.AllocationId} completed!\n" +
                        $"Trade Tier: {_dispatchMatching.TradeTier}\n" +
                        $"DA Quality Price: \u20B1{_dispatchMatching.DaPriceBenchmark:N2}/kg\n" +
                        $"Farmer Payout Ledger entry generated automatically.",
                        "Dispatch & Payout Generated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Dispatch Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleQCIInspection(bool isApproved)
        {
            if (comboBox3?.SelectedItem == null)
            {
                MessageBox.Show("No pending inventory batches selected.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string invId = comboBox3.SelectedItem.ToString().Split('|')[0].Trim();
            var batch = AppDatabase.Inventory.FirstOrDefault(b => b.BatchID == invId);
            if (batch == null) return;

            string grade = comboBox4?.SelectedItem?.ToString() ?? "Grade A";
            int score = numericUpDown2 != null ? (int)numericUpDown2.Value : 90;

            var record = _qciController.ProcessInspection(batch, currentAdminId, score, grade, isApproved);

            RefreshAllViews();
            MessageBox.Show($"Batch {invId} inspected ({record.InspectionId}): {batch.QciStatus} - {batch.QualityGrade}.",
                            "QCI Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshPayoutGrid()
        {
            if (dataGridView3 == null) return;

            string filter = comboBox5?.SelectedItem?.ToString() ?? "All";
            var filteredList = filter == "All"
                ? AppDatabase.PayoutLedgers
                : AppDatabase.PayoutLedgers.Where(p => p.PaymentStatus == filter).ToList();

            dataGridView3.DataSource = null;
            dataGridView3.DataSource = filteredList.Select(p => new
            {
                Payout_ID = p.PayoutId,
                Farmer_ID = p.FarmerId,
                Farmer_Name = p.FarmerName,
                Order_ID = p.OrderId,
                Authorized_By = p.PayerUserId,
                Total_Amount = $"\u20B1{p.TotalAmount:N2}",
                Payment_Status = p.PaymentStatus
            }).ToList();
            StyleGrid(dataGridView3);

            decimal paidSum = AppDatabase.PayoutLedgers
                .Where(p => p.PaymentStatus == "Paid")
                .Sum(p => p.TotalAmount);

            decimal pendingSum = AppDatabase.PayoutLedgers
                .Where(p => p.PaymentStatus == "Pending")
                .Sum(p => p.TotalAmount);

            if (label10 != null) label10.Text = $"Total Released: \u20B1{paidSum:N2}";
            if (label11 != null) label11.Text = $"Pending Payouts: \u20B1{pendingSum:N2}";
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            if (dataGridView3?.CurrentRow == null || dataGridView3.CurrentRow.Cells["Payout_ID"]?.Value == null) return;

            string payoutId = dataGridView3.CurrentRow.Cells["Payout_ID"].Value.ToString();
            var payout = AppDatabase.PayoutLedgers.FirstOrDefault(p => p.PayoutId == payoutId);
            if (payout == null) return;

            if (payout.PaymentStatus == "Paid")
            {
                MessageBox.Show("This payout has already been released.", "Already Paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            payout.PaymentStatus = "Paid";
            payout.PayerUserId = currentAdminId;

            RefreshPayoutGrid();
            MessageBox.Show($"Payout {payout.PayoutId} (\u20B1{payout.TotalAmount:N2}) released to {payout.FarmerName}!",
                            "Payout Released", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BrandSoftBorder;
            dgv.RowTemplate.Height = 38;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 44;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = BrandDarkGreen;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 201);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = BrandMintTint;
        }

        private void Form12_Load(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void button6_Click(object sender, EventArgs e)
        {
            AppDatabase.CurrentUser = null;
            Form1 homeForm = new Form1();
            homeForm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AdminProfileForm adminProfile = new AdminProfileForm();
            adminProfile.Show();
            this.Hide();
        }
    }
}