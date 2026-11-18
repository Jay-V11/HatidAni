namespace WinFormsApp1
{
    partial class Form11
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form11));
            pnlHeader = new Panel();
            pictureBox2 = new PictureBox();
            pnlUserDropdown = new Panel();
            lblUser = new Label();
            lblTitle = new Label();
            button7 = new Button();
            button1 = new Button();
            pnlBanner = new Panel();
            btnToggleEntry = new Button();
            btnToggleListings = new Button();
            lblFarmerInfo = new Label();
            lblFarmerName = new Label();
            workspaceGrid = new TableLayoutPanel();
            pnlEntryCard = new Panel();
            lblEntryHeader = new Label();
            lblCropType = new Label();
            cmbCropType = new ComboBox();
            lblVariety = new Label();
            txtVariety = new TextBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            lblHarvestDate = new Label();
            txtHarvestDate = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            btnAddCrop = new Button();
            pnlListingsCard = new Panel();
            dgvListings = new DataGridView();
            colCropType = new DataGridViewTextBoxColumn();
            colVariety = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblListingsHeader = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlUserDropdown.SuspendLayout();
            pnlBanner.SuspendLayout();
            workspaceGrid.SuspendLayout();
            pnlEntryCard.SuspendLayout();
            pnlListingsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListings).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.BackgroundImage = (Image)resources.GetObject("pnlHeader.BackgroundImage");
            pnlHeader.BackgroundImageLayout = ImageLayout.Stretch;
            pnlHeader.Controls.Add(pictureBox2);
            pnlHeader.Controls.Add(pnlUserDropdown);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4, 3, 4, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1924, 92);
            pnlHeader.TabIndex = 2;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(338, 92);
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pnlUserDropdown
            // 
            pnlUserDropdown.BackColor = Color.White;
            pnlUserDropdown.BorderStyle = BorderStyle.FixedSingle;
            pnlUserDropdown.Controls.Add(lblUser);
            pnlUserDropdown.Location = new Point(1937, 17);
            pnlUserDropdown.Margin = new Padding(4, 3, 4, 3);
            pnlUserDropdown.Name = "pnlUserDropdown";
            pnlUserDropdown.Size = new Size(256, 57);
            pnlUserDropdown.TabIndex = 0;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(27, 67, 44);
            lblUser.Location = new Point(18, 16);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(109, 18);
            lblUser.TabIndex = 0;
            lblUser.Text = "👤 Jobert A. ▼";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitle.Location = new Point(292, 30);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(0, 26);
            lblTitle.TabIndex = 1;
            // 
            // button7
            // 
            button7.BackgroundImage = (Image)resources.GetObject("button7.BackgroundImage");
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(464, 6);
            button7.Name = "button7";
            button7.Size = new Size(111, 38);
            button7.TabIndex = 11;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(464, 50);
            button1.Name = "button1";
            button1.Size = new Size(111, 38);
            button1.TabIndex = 4;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = Color.FromArgb(244, 249, 244);
            pnlBanner.BackgroundImage = (Image)resources.GetObject("pnlBanner.BackgroundImage");
            pnlBanner.BackgroundImageLayout = ImageLayout.Stretch;
            pnlBanner.Controls.Add(button1);
            pnlBanner.Controls.Add(button7);
            pnlBanner.Controls.Add(btnToggleEntry);
            pnlBanner.Controls.Add(btnToggleListings);
            pnlBanner.Controls.Add(lblFarmerInfo);
            pnlBanner.Controls.Add(lblFarmerName);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 92);
            pnlBanner.Margin = new Padding(4, 3, 4, 3);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(1924, 104);
            pnlBanner.TabIndex = 1;
            // 
            // btnToggleEntry
            // 
            btnToggleEntry.BackColor = Color.White;
            btnToggleEntry.FlatStyle = FlatStyle.Flat;
            btnToggleEntry.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnToggleEntry.ForeColor = Color.FromArgb(27, 67, 44);
            btnToggleEntry.Location = new Point(1712, 25);
            btnToggleEntry.Margin = new Padding(4, 3, 4, 3);
            btnToggleEntry.Name = "btnToggleEntry";
            btnToggleEntry.Size = new Size(175, 52);
            btnToggleEntry.TabIndex = 0;
            btnToggleEntry.Text = "➕ Crop Entry";
            btnToggleEntry.UseVisualStyleBackColor = false;
            // 
            // btnToggleListings
            // 
            btnToggleListings.BackColor = Color.FromArgb(27, 67, 44);
            btnToggleListings.FlatStyle = FlatStyle.Flat;
            btnToggleListings.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnToggleListings.ForeColor = Color.White;
            btnToggleListings.Location = new Point(1438, 25);
            btnToggleListings.Margin = new Padding(4, 3, 4, 3);
            btnToggleListings.Name = "btnToggleListings";
            btnToggleListings.Size = new Size(210, 52);
            btnToggleListings.TabIndex = 1;
            btnToggleListings.Text = "📦 Current Listings";
            btnToggleListings.UseVisualStyleBackColor = false;
            btnToggleListings.Click += btnToggleListings_Click;
            // 
            // lblFarmerInfo
            // 
            lblFarmerInfo.AutoSize = true;
            lblFarmerInfo.Font = new Font("Arial", 11F);
            lblFarmerInfo.ForeColor = Color.FromArgb(74, 85, 104);
            lblFarmerInfo.Image = (Image)resources.GetObject("lblFarmerInfo.Image");
            lblFarmerInfo.Location = new Point(23, 55);
            lblFarmerInfo.Margin = new Padding(4, 0, 4, 0);
            lblFarmerInfo.Name = "lblFarmerInfo";
            lblFarmerInfo.Size = new Size(426, 17);
            lblFarmerInfo.TabIndex = 2;
            lblFarmerInfo.Text = "Location: 14 Santiago St. Valenzuela City. | 📞 +63 922-351-3455";
            // 
            // lblFarmerName
            // 
            lblFarmerName.AutoSize = true;
            lblFarmerName.Font = new Font("Arial", 15F, FontStyle.Bold);
            lblFarmerName.ForeColor = Color.FromArgb(27, 67, 44);
            lblFarmerName.Image = (Image)resources.GetObject("lblFarmerName.Image");
            lblFarmerName.Location = new Point(23, 17);
            lblFarmerName.Margin = new Padding(4, 0, 4, 0);
            lblFarmerName.Name = "lblFarmerName";
            lblFarmerName.Size = new Size(351, 24);
            lblFarmerName.TabIndex = 3;
            lblFarmerName.Text = "Jobert Austria (Austria Family Farm)";
            // 
            // workspaceGrid
            // 
            workspaceGrid.BackgroundImage = (Image)resources.GetObject("workspaceGrid.BackgroundImage");
            workspaceGrid.BackgroundImageLayout = ImageLayout.Stretch;
            workspaceGrid.ColumnCount = 2;
            workspaceGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            workspaceGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            workspaceGrid.Controls.Add(pnlEntryCard, 0, 0);
            workspaceGrid.Controls.Add(pnlListingsCard, 1, 0);
            workspaceGrid.Dock = DockStyle.Fill;
            workspaceGrid.Location = new Point(0, 196);
            workspaceGrid.Margin = new Padding(4, 3, 4, 3);
            workspaceGrid.Name = "workspaceGrid";
            workspaceGrid.Padding = new Padding(23);
            workspaceGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            workspaceGrid.Size = new Size(1924, 865);
            workspaceGrid.TabIndex = 0;
            // 
            // pnlEntryCard
            // 
            pnlEntryCard.BackColor = Color.FromArgb(220, 238, 225);
            pnlEntryCard.BackgroundImage = (Image)resources.GetObject("pnlEntryCard.BackgroundImage");
            pnlEntryCard.BackgroundImageLayout = ImageLayout.Stretch;
            pnlEntryCard.Controls.Add(lblEntryHeader);
            pnlEntryCard.Controls.Add(lblCropType);
            pnlEntryCard.Controls.Add(cmbCropType);
            pnlEntryCard.Controls.Add(lblVariety);
            pnlEntryCard.Controls.Add(txtVariety);
            pnlEntryCard.Controls.Add(lblQuantity);
            pnlEntryCard.Controls.Add(txtQuantity);
            pnlEntryCard.Controls.Add(lblHarvestDate);
            pnlEntryCard.Controls.Add(txtHarvestDate);
            pnlEntryCard.Controls.Add(lblPrice);
            pnlEntryCard.Controls.Add(txtPrice);
            pnlEntryCard.Controls.Add(btnAddCrop);
            pnlEntryCard.Dock = DockStyle.Fill;
            pnlEntryCard.Location = new Point(27, 26);
            pnlEntryCard.Margin = new Padding(4, 3, 4, 3);
            pnlEntryCard.Name = "pnlEntryCard";
            pnlEntryCard.Padding = new Padding(23);
            pnlEntryCard.Size = new Size(649, 813);
            pnlEntryCard.TabIndex = 0;
            // 
            // lblEntryHeader
            // 
            lblEntryHeader.Font = new Font("Arial", 18F, FontStyle.Bold);
            lblEntryHeader.ForeColor = Color.FromArgb(27, 67, 44);
            lblEntryHeader.Image = (Image)resources.GetObject("lblEntryHeader.Image");
            lblEntryHeader.Location = new Point(10, 10);
            lblEntryHeader.Margin = new Padding(4, 0, 4, 0);
            lblEntryHeader.Name = "lblEntryHeader";
            lblEntryHeader.Size = new Size(138, 40);
            lblEntryHeader.TabIndex = 0;
            lblEntryHeader.Text = "Crop Entry";
            // 
            // lblCropType
            // 
            lblCropType.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblCropType.ForeColor = Color.FromArgb(27, 67, 44);
            lblCropType.Location = new Point(29, 87);
            lblCropType.Margin = new Padding(4, 0, 4, 0);
            lblCropType.Name = "lblCropType";
            lblCropType.Size = new Size(87, 25);
            lblCropType.TabIndex = 1;
            lblCropType.Text = "Crop type:";
            // 
            // cmbCropType
            // 
            cmbCropType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCropType.Font = new Font("Arial", 12F);
            cmbCropType.Items.AddRange(new object[] { "Leafy Greens", "Root Crops", "Grains & Cereals", "Fruit Vegetables", "Legumes & Beans" });
            cmbCropType.Location = new Point(29, 115);
            cmbCropType.Margin = new Padding(4, 3, 4, 3);
            cmbCropType.Name = "cmbCropType";
            cmbCropType.Size = new Size(601, 26);
            cmbCropType.TabIndex = 2;
            // 
            // lblVariety
            // 
            lblVariety.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblVariety.ForeColor = Color.FromArgb(27, 67, 44);
            lblVariety.Location = new Point(29, 179);
            lblVariety.Margin = new Padding(4, 0, 4, 0);
            lblVariety.Name = "lblVariety";
            lblVariety.Size = new Size(119, 25);
            lblVariety.TabIndex = 3;
            lblVariety.Text = "Name (Variety):";
            // 
            // txtVariety
            // 
            txtVariety.Font = new Font("Arial", 12F);
            txtVariety.Location = new Point(27, 207);
            txtVariety.Margin = new Padding(4, 3, 4, 3);
            txtVariety.Name = "txtVariety";
            txtVariety.Size = new Size(603, 26);
            txtVariety.TabIndex = 4;
            // 
            // lblQuantity
            // 
            lblQuantity.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblQuantity.ForeColor = Color.FromArgb(27, 67, 44);
            lblQuantity.Location = new Point(29, 271);
            lblQuantity.Margin = new Padding(4, 0, 4, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(642, 25);
            lblQuantity.TabIndex = 5;
            lblQuantity.Text = "Quantity (kg):";
            // 
            // txtQuantity
            // 
            txtQuantity.Font = new Font("Arial", 12F);
            txtQuantity.Location = new Point(29, 300);
            txtQuantity.Margin = new Padding(4, 3, 4, 3);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(601, 26);
            txtQuantity.TabIndex = 6;
            txtQuantity.Text = "0.00";
            // 
            // lblHarvestDate
            // 
            lblHarvestDate.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblHarvestDate.ForeColor = Color.FromArgb(27, 67, 44);
            lblHarvestDate.Location = new Point(29, 363);
            lblHarvestDate.Margin = new Padding(4, 0, 4, 0);
            lblHarvestDate.Name = "lblHarvestDate";
            lblHarvestDate.Size = new Size(642, 25);
            lblHarvestDate.TabIndex = 7;
            lblHarvestDate.Text = "Harvest Date:";
            // 
            // txtHarvestDate
            // 
            txtHarvestDate.Font = new Font("Arial", 12F);
            txtHarvestDate.Location = new Point(29, 392);
            txtHarvestDate.Margin = new Padding(4, 3, 4, 3);
            txtHarvestDate.Name = "txtHarvestDate";
            txtHarvestDate.Size = new Size(601, 26);
            txtHarvestDate.TabIndex = 8;
            txtHarvestDate.Text = "October 2026";
            // 
            // lblPrice
            // 
            lblPrice.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(27, 67, 44);
            lblPrice.Location = new Point(29, 456);
            lblPrice.Margin = new Padding(4, 0, 4, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(642, 25);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "Price per kg (₱):";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Arial", 12F);
            txtPrice.Location = new Point(29, 484);
            txtPrice.Margin = new Padding(4, 3, 4, 3);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(601, 26);
            txtPrice.TabIndex = 10;
            txtPrice.Text = "0.00";
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // btnAddCrop
            // 
            btnAddCrop.BackColor = Color.FromArgb(197, 155, 95);
            btnAddCrop.FlatStyle = FlatStyle.Flat;
            btnAddCrop.Font = new Font("Arial", 14F, FontStyle.Bold);
            btnAddCrop.ForeColor = Color.White;
            btnAddCrop.Location = new Point(29, 629);
            btnAddCrop.Margin = new Padding(4, 3, 4, 3);
            btnAddCrop.Name = "btnAddCrop";
            btnAddCrop.Size = new Size(574, 58);
            btnAddCrop.TabIndex = 11;
            btnAddCrop.Text = "Add Crop to Listings";
            btnAddCrop.UseVisualStyleBackColor = false;
            btnAddCrop.Click += btnAddCrop_Click;
            // 
            // pnlListingsCard
            // 
            pnlListingsCard.BackColor = Color.White;
            pnlListingsCard.BackgroundImage = (Image)resources.GetObject("pnlListingsCard.BackgroundImage");
            pnlListingsCard.Controls.Add(dgvListings);
            pnlListingsCard.Controls.Add(lblListingsHeader);
            pnlListingsCard.Dock = DockStyle.Fill;
            pnlListingsCard.Location = new Point(684, 26);
            pnlListingsCard.Margin = new Padding(4, 3, 4, 3);
            pnlListingsCard.Name = "pnlListingsCard";
            pnlListingsCard.Padding = new Padding(23);
            pnlListingsCard.Size = new Size(1213, 813);
            pnlListingsCard.TabIndex = 1;
            // 
            // dgvListings
            // 
            dgvListings.AllowUserToAddRows = false;
            dgvListings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListings.BackgroundColor = Color.OldLace;
            dgvListings.Columns.AddRange(new DataGridViewColumn[] { colCropType, colVariety, colStock, colPrice, colStatus });
            dgvListings.Dock = DockStyle.Fill;
            dgvListings.Location = new Point(23, 69);
            dgvListings.Margin = new Padding(4, 3, 4, 3);
            dgvListings.Name = "dgvListings";
            dgvListings.Size = new Size(1167, 721);
            dgvListings.TabIndex = 0;
            dgvListings.CellContentClick += dgvListings_CellContentClick;
            // 
            // colCropType
            // 
            colCropType.HeaderText = "Crop Type";
            colCropType.Name = "colCropType";
            // 
            // colVariety
            // 
            colVariety.HeaderText = "Variety Name";
            colVariety.Name = "colVariety";
            // 
            // colStock
            // 
            colStock.HeaderText = "Stock (kg)";
            colStock.Name = "colStock";
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price / kg";
            colPrice.Name = "colPrice";
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // lblListingsHeader
            // 
            lblListingsHeader.BackColor = Color.OldLace;
            lblListingsHeader.Dock = DockStyle.Top;
            lblListingsHeader.Font = new Font("Arial", 18F, FontStyle.Bold);
            lblListingsHeader.ForeColor = Color.FromArgb(27, 67, 44);
            lblListingsHeader.ImageAlign = ContentAlignment.TopRight;
            lblListingsHeader.Location = new Point(23, 23);
            lblListingsHeader.Margin = new Padding(4, 0, 4, 0);
            lblListingsHeader.Name = "lblListingsHeader";
            lblListingsHeader.Size = new Size(1167, 46);
            lblListingsHeader.TabIndex = 1;
            lblListingsHeader.Text = "Current Inventory & Active Listings";
            lblListingsHeader.Click += lblListingsHeader_Click;
            // 
            // Form11
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 245, 233);
            ClientSize = new Size(1924, 1061);
            Controls.Add(workspaceGrid);
            Controls.Add(pnlBanner);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form11";
            Text = "HatidAni";
            WindowState = FormWindowState.Maximized;
            Load += Form11_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlUserDropdown.ResumeLayout(false);
            pnlUserDropdown.PerformLayout();
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            workspaceGrid.ResumeLayout(false);
            pnlEntryCard.ResumeLayout(false);
            pnlEntryCard.PerformLayout();
            pnlListingsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListings).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlUserDropdown;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel pnlBanner;
        private System.Windows.Forms.Label lblFarmerName;
        private System.Windows.Forms.Label lblFarmerInfo;
        private System.Windows.Forms.Button btnToggleListings;
        private System.Windows.Forms.Button btnToggleEntry;
        private System.Windows.Forms.TableLayoutPanel workspaceGrid;
        private System.Windows.Forms.Panel pnlEntryCard;
        private System.Windows.Forms.Label lblEntryHeader;
        private System.Windows.Forms.Label lblCropType;
        private System.Windows.Forms.ComboBox cmbCropType;
        private System.Windows.Forms.Label lblVariety;
        private System.Windows.Forms.TextBox txtVariety;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblHarvestDate;
        private System.Windows.Forms.TextBox txtHarvestDate;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnAddCrop;
        private System.Windows.Forms.Panel pnlListingsCard;
        private System.Windows.Forms.Label lblListingsHeader;
        private System.Windows.Forms.DataGridView dgvListings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCropType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVariety;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private Button button1;
        private Button button7;
        private PictureBox pictureBox2;
    }
}