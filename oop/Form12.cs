// ================= FILE: Form12.cs =================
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

        private string currentAdminUsername = "admin";

        private readonly Color BrandDarkGreen = Color.FromArgb(38, 70, 49);
        private readonly Color BrandMidGreen = Color.FromArgb(46, 125, 50);
        private readonly Color BrandMintTint = Color.FromArgb(244, 250, 241);
        private readonly Color BrandSoftBorder = Color.FromArgb(212, 226, 210);

        private Label lblKpiDispatch = null!;
        private Label lblKpiQci = null!;
        private Label lblQciPreview = null!;

        private ComboBox cmbFirmness = null!;
        private NumericUpDown nudDefectPercent = null!;

        public Form12()
        {
            InitializeComponent();
            _repository = new CoopRepository();
            _qciController = new QCIController(_repository);
            _dispatchMatching = new DispatchMatching(_repository);

            if (AppDatabase.CurrentUser is Admin admin)
            {
                currentAdminUsername = admin.Username;
            }
            else if (AppDatabase.Admins.Count > 0)
            {
                AppDatabase.CurrentUser = AppDatabase.Admins[0];
                currentAdminUsername = AppDatabase.Admins[0].Username;
            }

            ApplyCustomThemeAndDesigns();
            BuildAdditionalQciStandardsControls();
            ConfigureDispatchAndQciControls();

            // Link Visual Score, Firmness Check, and Defect/Spoilage % -> Assigned Grade & SRP
            numericUpDown2.Minimum = 0;
            numericUpDown2.Maximum = 100;
            numericUpDown2.Value = 92;

            numericUpDown2.ValueChanged += (s, e) => SyncGradeAndSrpFromInputs();
            cmbFirmness.SelectedIndexChanged += (s, e) => SyncGradeAndSrpFromInputs();
            nudDefectPercent.ValueChanged += (s, e) => SyncGradeAndSrpFromInputs();
            comboBox3.SelectedIndexChanged += (s, e) => SyncGradeAndSrpFromInputs();

            if (comboBox5.Items.Count > 0) comboBox5.SelectedIndex = 0;

            RefreshAllViews();
            SyncGradeAndSrpFromInputs();

            button1.Click += Button1_Click;
            button2.Click += (s, e) =>
            {
                if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
                if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            };
            button3.Click += (s, e) => ProcessInspection(true);
            button4.Click += (s, e) => ProcessInspection(false);
            button5.Click += Button5_Click;
            comboBox5.SelectedIndexChanged += (s, e) => RefreshPayoutGrid();
        }

        private void BuildAdditionalQciStandardsControls()
        {
            Control qciContainer = numericUpDown2.Parent ?? tabPage2;

            int labelX = 20;
            foreach (Control c in qciContainer.Controls)
            {
                if (c is Label lbl && lbl.Left < numericUpDown2.Left && lbl.Top >= comboBox3.Top)
                {
                    labelX = lbl.Left;
                    break;
                }
            }

            int inputX = numericUpDown2.Left;
            int inputWidth = Math.Max(numericUpDown2.Width, comboBox4.Width);
            int startY = Math.Max(numericUpDown2.Bottom, comboBox4.Bottom) + 14;

            Label lblFirmness = new Label
            {
                Name = "lblFirmnessCheck",
                Text = "Firmness / Freshness:",
                Location = new Point(labelX, startY + 6),
                AutoSize = true,
                ForeColor = BrandDarkGreen
            };

            cmbFirmness = new ComboBox
            {
                Name = "cmbFirmnessCheck",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(inputX, startY),
                Width = inputWidth
            };
            cmbFirmness.Items.AddRange(new object[] { "Firm", "Slightly Soft", "Soft/Wilted" });
            cmbFirmness.SelectedIndex = 0;

            int secondRowY = startY + 46;

            Label lblDefect = new Label
            {
                Name = "lblDefectSpoilage",
                Text = "Defect / Spoilage %:",
                Location = new Point(labelX, secondRowY + 6),
                AutoSize = true,
                ForeColor = BrandDarkGreen
            };

            nudDefectPercent = new NumericUpDown
            {
                Name = "nudDefectSpoilage",
                Location = new Point(inputX, secondRowY),
                Width = inputWidth,
                Minimum = 0,
                Maximum = 100,
                DecimalPlaces = 1,
                Increment = 0.5m,
                Value = 0.0m,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular)
            };

            qciContainer.Controls.Add(lblFirmness);
            qciContainer.Controls.Add(cmbFirmness);
            qciContainer.Controls.Add(lblDefect);
            qciContainer.Controls.Add(nudDefectPercent);

            // Shift Approve / Reject buttons below the new inspection fields so nothing overlaps
            int requiredButtonTop = secondRowY + 48;
            if (button3.Top < requiredButtonTop)
            {
                int shiftDelta = requiredButtonTop - button3.Top;
                button3.Top += shiftDelta;
                button4.Top += shiftDelta;

                if (qciContainer is GroupBox && qciContainer.Bottom < button3.Bottom + 20)
                {
                    qciContainer.Height = button3.Bottom + 20;
                }
            }
        }

        private void SyncGradeAndSrpFromInputs()
        {
            int score = (int)numericUpDown2.Value;
            string firmness = cmbFirmness?.SelectedItem?.ToString() ?? "Firm";
            decimal defectPct = nudDefectPercent?.Value ?? 0m;

            string evaluatedGrade = AppDatabase.EvaluateQualityGrade(
                score,
                firmness,
                defectPct,
                out string evaluationBasis);

            if (comboBox4.Items.Contains(evaluatedGrade))
            {
                comboBox4.SelectedItem = evaluatedGrade;
            }
            comboBox4.Enabled = false;

            string selectedCategory = "Perishables";
            if (comboBox3.SelectedItem != null)
            {
                string invId = comboBox3.SelectedItem.ToString()!.Split(' ')[0];
                var batch = AppDatabase.Inventory.FirstOrDefault(b => b.BatchID == invId);
                if (batch != null) selectedCategory = batch.Category;
            }

            decimal srp = AppDatabase.ComputeSRPByGrade(selectedCategory, evaluatedGrade);

            if (lblQciPreview != null)
            {
                lblQciPreview.Text = $"Result: {evaluatedGrade}  |  SRP: ₱{srp:N2}/kg  |  {evaluationBasis}";
            }
        }

        private void ConfigureDispatchAndQciControls()
        {
            // Hide any weight input/label on the Dispatch tab
            foreach (Control ctrl in GetAllChildControls(tabPage1))
            {
                if (ctrl is NumericUpDown nud) nud.Visible = false;
                if (ctrl is Label lbl && lbl.Text.Contains("Weight", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Visible = false;
                }
            }

            EnlargeCombosAndLabelsInContainer(tabPage1, labelFontSize: 13F, comboFontSize: 13F, comboHeight: 38);
            EnlargeCombosAndLabelsInContainer(tabPage2, labelFontSize: 12F, comboFontSize: 12F, comboHeight: 36);
        }

        private void EnlargeCombosAndLabelsInContainer(Control container, float labelFontSize, float comboFontSize, int comboHeight)
        {
            if (container == null) return;
            foreach (Control ctrl in GetAllChildControls(container))
            {
                if (ctrl is Label lbl && lbl != lblKpiDispatch && lbl != lblKpiQci && lbl != lblQciPreview)
                {
                    lbl.Font = new Font("Segoe UI", labelFontSize, FontStyle.Bold);
                    lbl.AutoSize = true;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.Font = new Font("Segoe UI", comboFontSize, FontStyle.Regular);
                    cmb.IntegralHeight = false;
                    cmb.Height = comboHeight;
                }
            }
        }

        private static IEnumerable<Control> GetAllChildControls(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                foreach (Control grandChild in GetAllChildControls(child))
                {
                    yield return grandChild;
                }
            }
        }

        private void ApplyCustomThemeAndDesigns()
        {
            this.DoubleBuffered = true;
            panel1.BackColor = Color.FromArgb(253, 245, 230);
            panel1.Height = 80;

            panel1.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush barBrush = new SolidBrush(BrandDarkGreen))
                    g.FillRectangle(barBrush, 0, panel1.Height - 4, panel1.Width, 4);

                string adminDisplay = AppDatabase.CurrentUser != null
                    ? $"{AppDatabase.CurrentUser.Name} (@{currentAdminUsername})"
                    : $"@{currentAdminUsername}";

                Rectangle badgeRect = new Rectangle(panel1.Width - 340, 22, 310, 34);
                using (SolidBrush pillBg = new SolidBrush(BrandMintTint))
                using (Pen pillBorder = new Pen(BrandMidGreen, 1.5f))
                using (Font badgeFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (SolidBrush badgeText = new SolidBrush(BrandDarkGreen))
                {
                    g.FillRectangle(pillBg, badgeRect);
                    g.DrawRectangle(pillBorder, badgeRect);
                    g.DrawString($"ADMIN: {adminDisplay}", badgeFont, badgeText, new PointF(badgeRect.X + 12, badgeRect.Y + 8));
                }
            };
            panel1.Resize += (s, e) => panel1.Invalidate();

            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.ItemSize = new Size(240, 42);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.DrawItem += (s, e) =>
            {
                TabPage page = tabControl1.TabPages[e.Index];
                bool isSelected = (e.Index == tabControl1.SelectedIndex);

                Color bg = isSelected ? BrandDarkGreen : Color.FromArgb(236, 244, 234);
                Color fg = isSelected ? Color.White : BrandDarkGreen;

                using (SolidBrush brush = new SolidBrush(bg))
                    e.Graphics.FillRectangle(brush, e.Bounds);

                TextRenderer.DrawText(
                    e.Graphics,
                    page.Text,
                    new Font("Segoe UI", 10.5F, isSelected ? FontStyle.Bold : FontStyle.Regular),
                    e.Bounds,
                    fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            };

            lblKpiDispatch = CreateKpiBanner(tabPage1, "APPROVED BATCHES READY FOR DISPATCH: calculating...");
            lblKpiQci = CreateKpiBanner(tabPage2, "PENDING QUALITY INSPECTIONS: calculating...");

            lblQciPreview = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.FromArgb(232, 245, 233),
                ForeColor = BrandDarkGreen,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 15, 0)
            };
            tabPage2.Controls.Add(lblQciPreview);
            lblQciPreview.SendToBack();

            StyleContainerCard(groupBox1);
            StyleContainerCard(groupBox2);
            panel2.BackColor = BrandMintTint;
            panel2.BorderStyle = BorderStyle.FixedSingle;

            StyleActionButton(button1, BrandMidGreen, Color.White);
            StyleActionButton(button2, Color.FromArgb(230, 235, 230), BrandDarkGreen);
            StyleActionButton(button3, BrandMidGreen, Color.White);
            StyleActionButton(button4, Color.FromArgb(198, 40, 40), Color.White);
            StyleActionButton(button5, BrandMidGreen, Color.White);

            dataGridView1.CellFormatting += Grid_CellFormatting;
            dataGridView2.CellFormatting += Grid_CellFormatting;
            dataGridView3.CellFormatting += Grid_CellFormatting;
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

        private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            string val = e.Value.ToString() ?? string.Empty;

            if (val == "Paid" || val == "Approved" || val == "Grade A" || val == "Allocated" || val == "Firm")
            {
                e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
                e.CellStyle.BackColor = Color.FromArgb(232, 245, 233);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            else if (val == "Pending" || val == "Grade B" || val == "Grade C" || val == "Slightly Soft")
            {
                e.CellStyle.ForeColor = Color.FromArgb(230, 81, 0);
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 224);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            else if (val == "Rejected" || val == "Cancelled" || val == "Soft/Wilted")
            {
                e.CellStyle.ForeColor = Color.FromArgb(183, 28, 28);
                e.CellStyle.BackColor = Color.FromArgb(255, 235, 238);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

        private void RefreshAllViews()
        {
            // 1. Dispatch Tab
            textBox1.Text = $"ALC-{(AppDatabase.DispatchHistory.Count + 1):D3}";

            comboBox1.Items.Clear();
            var pendingOrders = AppDatabase.VendorOrders.Where(o => o.OrderStatus == "Pending").ToList();
            foreach (var o in pendingOrders)
            {
                comboBox1.Items.Add($"{o.OrderID} - {o.StallName} ({o.RequestedCrop})");
            }
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;

            comboBox2.Items.Clear();
            var approvedBatches = AppDatabase.Inventory
                .Where(b => !b.IsCancelled && AppDatabase.GetBatchQciStatus(b.BatchID) == "Approved" && b.WeightKg > 0 && b.GetRemainingDays() > 0)
                .ToList();

            foreach (var b in approvedBatches)
            {
                string grade = AppDatabase.GetBatchGrade(b.BatchID);
                decimal srp = AppDatabase.GetBatchSRP(b.BatchID);
                comboBox2.Items.Add($"{b.BatchID} - {b.Variety} ({grade} | SRP ₱{srp:N2}/kg | {b.GetRemainingDays()}d left)");
            }
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;

            lblKpiDispatch.Text = $"  APPROVED BATCHES READY: {approvedBatches.Count}   |   PENDING VENDOR PREORDERS: {pendingOrders.Count}   |   TOTAL DISPATCHES: {AppDatabase.DispatchHistory.Count}";

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = AppDatabase.DispatchHistory.ToList();
            StyleGrid(dataGridView1);

            // 2. Quality Inspection Tab
            textBox2.Text = $"QCI-{(AppDatabase.QCIHistory.Count + 1):D3}";

            comboBox3.Items.Clear();
            var pendingBatches = AppDatabase.Inventory
                .Where(b => !b.IsCancelled && AppDatabase.GetBatchQciStatus(b.BatchID) == "Pending")
                .ToList();
            foreach (var b in pendingBatches)
            {
                comboBox3.Items.Add($"{b.BatchID} - {b.Variety} ({b.Category} by @{b.FarmerUsername})");
            }
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;

            lblKpiQci.Text = $"  BATCHES AWAITING QCI: {pendingBatches.Count}   |   COMPLETED INSPECTIONS: {AppDatabase.QCIHistory.Count}";

            dataGridView2.DataSource = null;
            dataGridView2.DataSource = AppDatabase.QCIHistory.ToList();
            StyleGrid(dataGridView2);

            // 3. Payout History Tab
            RefreshPayoutGrid();
        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Select both a Pending Vendor Preorder and a QCI-Approved Inventory batch.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string orderId = comboBox1.SelectedItem.ToString()!.Split(' ')[0];
                string invId = comboBox2.SelectedItem.ToString()!.Split(' ')[0];

                VendorPreOrder? order = AppDatabase.VendorOrders.FirstOrDefault(o => o.OrderID == orderId);
                ProduceBatch? batch = AppDatabase.Inventory.FirstOrDefault(b => b.BatchID == invId);

                if (order == null || batch == null) return;

                bool success = _dispatchMatching.ProcessDispatch(batch, order, currentAdminUsername);

                if (success)
                {
                    RefreshAllViews();
                    MessageBox.Show(
                        $"Dispatch Allocation {_dispatchMatching.AllocationId} saved!\n" +
                        $"Order {order.OrderID} matched with Batch {batch.BatchID}.\n" +
                        $"DA Grade-Adjusted SRP: ₱{_dispatchMatching.DaPriceBenchmark:N2}/kg\n" +
                        $"Linked Farmer Payout generated in Payout Ledger.",
                        "Dispatch Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Dispatch Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ProcessInspection(bool isApproved)
        {
            if (comboBox3.SelectedItem == null)
            {
                MessageBox.Show("No pending inventory batches selected.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string invId = comboBox3.SelectedItem.ToString()!.Split(' ')[0];
            ProduceBatch? batch = AppDatabase.Inventory.FirstOrDefault(b => b.BatchID == invId);
            if (batch == null) return;

            int score = (int)numericUpDown2.Value;
            string firmness = cmbFirmness.SelectedItem?.ToString() ?? "Firm";
            decimal defectPct = nudDefectPercent.Value;

            string evaluatedGrade = AppDatabase.EvaluateQualityGrade(score, firmness, defectPct, out string basis);
            string rejectionReason = string.Empty;

            if (!isApproved || evaluatedGrade == "Rejected")
            {
                isApproved = false;
                rejectionReason = PromptForReason(
                    $"Enter rejection/cancellation reason for Batch {batch.BatchID} ({batch.Variety}):\n({basis})",
                    "Batch Rejection Reason");

                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    MessageBox.Show("A rejection reason is required to reject/cancel a batch.", "Reason Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            QCInspectionRecord record = _qciController.ProcessInspection(
                batch,
                currentAdminUsername,
                score,
                firmness,
                defectPct,
                isApproved,
                rejectionReason
            );

            // Reset QCI inputs for the next inspection
            numericUpDown2.Value = 92;
            cmbFirmness.SelectedIndex = 0;
            nudDefectPercent.Value = 0.0m;

            RefreshAllViews();
            SyncGradeAndSrpFromInputs();

            MessageBox.Show(
                $"Inspection {record.InspectionId} completed!\n" +
                $"Batch {batch.BatchID} ({batch.Variety}) → {record.Status} ({record.AssignedGrade})\n" +
                $"Visual Score: {record.VisualScore}/100 | Firmness: {record.FirmnessCheck} | Defects: {record.DefectSpoilagePercent:N1}%\n" +
                (record.Status == "Approved"
                    ? $"Suggested Retail Price (SRP): ₱{record.SuggestedRetailPrice:N2}/kg"
                    : $"Rejection Reason: {record.RejectionReason}"),
                "QCI Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static string PromptForReason(string promptText, string caption)
        {
            using Form prompt = new Form
            {
                Width = 480,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lbl = new Label { Left = 20, Top = 15, Width = 420, Height = 40, Text = promptText };
            TextBox txt = new TextBox { Left = 20, Top = 62, Width = 420 };
            Button btnOk = new Button { Text = "Confirm", Left = 260, Width = 85, Top = 105, DialogResult = DialogResult.OK };
            Button btnCancel = new Button { Text = "Cancel", Left = 355, Width = 85, Top = 105, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(lbl);
            prompt.Controls.Add(txt);
            prompt.Controls.Add(btnOk);
            prompt.Controls.Add(btnCancel);
            prompt.AcceptButton = btnOk;
            prompt.CancelButton = btnCancel;

            return prompt.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : string.Empty;
        }

        private void RefreshPayoutGrid()
        {
            string filter = comboBox5.SelectedItem?.ToString() ?? "All";
            var filteredList = filter == "All"
                ? AppDatabase.PayoutLedgers.ToList()
                : AppDatabase.PayoutLedgers.Where(p => p.PaymentStatus.Equals(filter, StringComparison.OrdinalIgnoreCase)).ToList();

            dataGridView3.DataSource = null;
            dataGridView3.DataSource = filteredList;
            StyleGrid(dataGridView3);

            decimal paidSum = AppDatabase.PayoutLedgers
                .Where(p => p.PaymentStatus == "Paid")
                .Sum(p => p.TotalAmount);

            decimal pendingSum = AppDatabase.PayoutLedgers
                .Where(p => p.PaymentStatus == "Pending")
                .Sum(p => p.TotalAmount);

            label10.Text = $"Total Released: ₱{paidSum:N2}";
            label11.Text = $"Pending Payouts: ₱{pendingSum:N2}";
        }

        private void Button5_Click(object? sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow?.DataBoundItem is not FarmerPayoutLedger payout)
            {
                MessageBox.Show("Select a payout row first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (payout.PaymentStatus == "Paid")
            {
                MessageBox.Show("This payout has already been released.", "Already Paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            payout.PaymentStatus = "Paid";
            var farmer = AppDatabase.Farmers.FirstOrDefault(f => f.Username == payout.FarmerUsername);
            farmer?.AddPayoutCredit(payout.TotalAmount);

            RefreshPayoutGrid();
            MessageBox.Show(
                $"Payout {payout.PayoutId} (Allocation {payout.AllocationId}) of ₱{payout.TotalAmount:N2} released to {payout.FarmerName}!",
                "Payout Released",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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

        private void button6_Click(object sender, EventArgs e)
        {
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

        private void tabPage1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}