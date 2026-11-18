namespace HatidAni
{
    partial class CheckoutForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckoutForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lblHeaderSubtitle = new Label();
            pnlCard = new Panel();
            lblGrandTotalValue = new Label();
            lblGrandTotalTitle = new Label();
            pnlDivider = new Panel();
            lblDeliveryFeeValue = new Label();
            lblDeliveryFeeTitle = new Label();
            lblSubtotalValue = new Label();
            lblSubtotalTitle = new Label();
            cmbPaymentTerm = new ComboBox();
            lblPaymentTerm = new Label();
            txtContactNumber = new TextBox();
            lblContactNumber = new Label();
            txtCustomerAddress = new TextBox();
            lblCustomerAddress = new Label();
            txtCustomerName = new TextBox();
            lblCustomerName = new Label();
            dgvOrderItems = new DataGridView();
            colItem = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            btnBackToShop = new Button();
            btnConfirmOrder = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(245, 250, 238);
            pnlHeader.BackgroundImage = (Image)resources.GetObject("pnlHeader.BackgroundImage");
            pnlHeader.Controls.Add(pictureBox2);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1920, 131);
            pnlHeader.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(471, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(965, 166);
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(24, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(210, 76);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(25, 35, 22);
            
            lblHeaderSubtitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblHeaderSubtitle.Location = new Point(596, 25);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(706, 45);
            lblHeaderSubtitle.TabIndex = 2;
            lblHeaderSubtitle.Text = "Your Daily Harvest of Fresh Organic Summary";
            lblHeaderSubtitle.Click += lblHeaderSubtitle_Click;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.FromArgb(248, 250, 246);
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblGrandTotalValue);
            pnlCard.Controls.Add(lblGrandTotalTitle);
            pnlCard.Controls.Add(pnlDivider);
            pnlCard.Controls.Add(lblDeliveryFeeValue);
            pnlCard.Controls.Add(lblDeliveryFeeTitle);
            pnlCard.Controls.Add(lblSubtotalValue);
            pnlCard.Controls.Add(lblSubtotalTitle);
            pnlCard.Controls.Add(cmbPaymentTerm);
            pnlCard.Controls.Add(lblPaymentTerm);
            pnlCard.Controls.Add(txtContactNumber);
            pnlCard.Controls.Add(lblContactNumber);
            pnlCard.Controls.Add(txtCustomerAddress);
            pnlCard.Controls.Add(lblCustomerAddress);
            pnlCard.Controls.Add(txtCustomerName);
            pnlCard.Controls.Add(lblCustomerName);
            pnlCard.Controls.Add(dgvOrderItems);
            pnlCard.Location = new Point(160, 130);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1600, 810);
            pnlCard.TabIndex = 1;
            // 
            // lblGrandTotalValue
            // 
            lblGrandTotalValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGrandTotalValue.ForeColor = Color.FromArgb(33, 66, 30);
            lblGrandTotalValue.Location = new Point(1260, 546);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Size = new Size(295, 38);
            lblGrandTotalValue.TabIndex = 15;
            lblGrandTotalValue.Text = "₱100.00";
            lblGrandTotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrandTotalTitle
            // 
            lblGrandTotalTitle.AutoSize = true;
            lblGrandTotalTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGrandTotalTitle.ForeColor = Color.FromArgb(33, 66, 30);
            lblGrandTotalTitle.Location = new Point(1080, 550);
            lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            lblGrandTotalTitle.Size = new Size(177, 32);
            lblGrandTotalTitle.TabIndex = 14;
            lblGrandTotalTitle.Text = "Total Amount:";
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(195, 210, 190);
            pnlDivider.Location = new Point(1080, 532);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(475, 2);
            pnlDivider.TabIndex = 13;
            // 
            // lblDeliveryFeeValue
            // 
            lblDeliveryFeeValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDeliveryFeeValue.ForeColor = Color.Black;
            lblDeliveryFeeValue.Location = new Point(1300, 488);
            lblDeliveryFeeValue.Name = "lblDeliveryFeeValue";
            lblDeliveryFeeValue.Size = new Size(255, 28);
            lblDeliveryFeeValue.TabIndex = 12;
            lblDeliveryFeeValue.Text = "₱100.00";
            lblDeliveryFeeValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDeliveryFeeTitle
            // 
            lblDeliveryFeeTitle.AutoSize = true;
            lblDeliveryFeeTitle.Font = new Font("Segoe UI", 14F);
            lblDeliveryFeeTitle.ForeColor = Color.FromArgb(55, 65, 55);
            lblDeliveryFeeTitle.Location = new Point(1080, 488);
            lblDeliveryFeeTitle.Name = "lblDeliveryFeeTitle";
            lblDeliveryFeeTitle.Size = new Size(118, 25);
            lblDeliveryFeeTitle.TabIndex = 11;
            lblDeliveryFeeTitle.Text = "Delivery Fee:";
            // 
            // lblSubtotalValue
            // 
            lblSubtotalValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSubtotalValue.ForeColor = Color.Black;
            lblSubtotalValue.Location = new Point(1300, 445);
            lblSubtotalValue.Name = "lblSubtotalValue";
            lblSubtotalValue.Size = new Size(255, 28);
            lblSubtotalValue.TabIndex = 10;
            lblSubtotalValue.Text = "₱0.00";
            lblSubtotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            lblSubtotalTitle.AutoSize = true;
            lblSubtotalTitle.Font = new Font("Segoe UI", 14F);
            lblSubtotalTitle.ForeColor = Color.FromArgb(55, 65, 55);
            lblSubtotalTitle.Location = new Point(1080, 445);
            lblSubtotalTitle.Name = "lblSubtotalTitle";
            lblSubtotalTitle.Size = new Size(86, 25);
            lblSubtotalTitle.TabIndex = 9;
            lblSubtotalTitle.Text = "Subtotal:";
            // 
            // cmbPaymentTerm
            // 
            cmbPaymentTerm.BackColor = Color.White;
            cmbPaymentTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentTerm.Font = new Font("Segoe UI", 12F);
            cmbPaymentTerm.FormattingEnabled = true;
            cmbPaymentTerm.Items.AddRange(new object[] { "GCash", "Cash on Delivery (COD)", "Vendor Credit Balance" });
            cmbPaymentTerm.Location = new Point(45, 727);
            cmbPaymentTerm.Name = "cmbPaymentTerm";
            cmbPaymentTerm.Size = new Size(340, 29);
            cmbPaymentTerm.TabIndex = 8;
            // 
            // lblPaymentTerm
            // 
            lblPaymentTerm.AutoSize = true;
            lblPaymentTerm.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentTerm.ForeColor = Color.FromArgb(33, 66, 30);
            lblPaymentTerm.Location = new Point(45, 700);
            lblPaymentTerm.Name = "lblPaymentTerm";
            lblPaymentTerm.Size = new Size(120, 21);
            lblPaymentTerm.TabIndex = 7;
            lblPaymentTerm.Text = "Payment Term";
            // 
            // txtContactNumber
            // 
            txtContactNumber.BackColor = Color.FromArgb(253, 226, 202);
            txtContactNumber.BorderStyle = BorderStyle.FixedSingle;
            txtContactNumber.Font = new Font("Segoe UI", 12.5F);
            txtContactNumber.Location = new Point(45, 652);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(680, 30);
            txtContactNumber.TabIndex = 6;
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblContactNumber.ForeColor = Color.FromArgb(33, 66, 30);
            lblContactNumber.Location = new Point(45, 625);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(136, 21);
            lblContactNumber.TabIndex = 5;
            lblContactNumber.Text = "Contact Number";
            // 
            // txtCustomerAddress
            // 
            txtCustomerAddress.BackColor = Color.FromArgb(253, 226, 202);
            txtCustomerAddress.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerAddress.Font = new Font("Segoe UI", 12F);
            txtCustomerAddress.Location = new Point(45, 539);
            txtCustomerAddress.Multiline = true;
            txtCustomerAddress.Name = "txtCustomerAddress";
            txtCustomerAddress.Size = new Size(680, 68);
            txtCustomerAddress.TabIndex = 4;
            // 
            // lblCustomerAddress
            // 
            lblCustomerAddress.AutoSize = true;
            lblCustomerAddress.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCustomerAddress.ForeColor = Color.FromArgb(33, 66, 30);
            lblCustomerAddress.Location = new Point(45, 512);
            lblCustomerAddress.Name = "lblCustomerAddress";
            lblCustomerAddress.Size = new Size(208, 21);
            lblCustomerAddress.TabIndex = 3;
            lblCustomerAddress.Text = "Market / Delivery Address";
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = Color.FromArgb(253, 226, 202);
            txtCustomerName.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerName.Font = new Font("Segoe UI", 12.5F);
            txtCustomerName.Location = new Point(45, 462);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(680, 30);
            txtCustomerName.TabIndex = 2;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(33, 66, 30);
            lblCustomerName.Location = new Point(45, 435);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(203, 21);
            lblCustomerName.TabIndex = 1;
            lblCustomerName.Text = "Vendor / Customer Name";
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.AllowUserToResizeRows = false;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.BorderStyle = BorderStyle.None;
            dgvOrderItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOrderItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 244, 228);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(33, 66, 30);
            dataGridViewCellStyle1.Padding = new Padding(10, 6, 10, 6);
            dgvOrderItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvOrderItems.ColumnHeadersHeight = 48;
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOrderItems.Columns.AddRange(new DataGridViewColumn[] { colItem, colQuantity, colUnitPrice, colSubtotal });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(35, 35, 35);
            dataGridViewCellStyle2.Padding = new Padding(10, 4, 10, 4);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 247, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvOrderItems.DefaultCellStyle = dataGridViewCellStyle2;
            dgvOrderItems.EnableHeadersVisualStyles = false;
            dgvOrderItems.GridColor = Color.FromArgb(230, 235, 228);
            dgvOrderItems.Location = new Point(45, 30);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.RowTemplate.Height = 40;
            dgvOrderItems.Size = new Size(1510, 380);
            dgvOrderItems.TabIndex = 0;
            dgvOrderItems.CellContentClick += dgvOrderItems_CellContentClick;
            // 
            // colItem
            // 
            colItem.FillWeight = 40F;
            colItem.HeaderText = "Vegetable / Crop Item";
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 20F;
            colQuantity.HeaderText = "Quantity (kg)";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colUnitPrice
            // 
            colUnitPrice.FillWeight = 20F;
            colUnitPrice.HeaderText = "Unit Price";
            colUnitPrice.Name = "colUnitPrice";
            colUnitPrice.ReadOnly = true;
            // 
            // colSubtotal
            // 
            colSubtotal.FillWeight = 20F;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.ReadOnly = true;
            // 
            // btnBackToShop
            // 
            btnBackToShop.BackColor = Color.FromArgb(224, 246, 204);
            btnBackToShop.Cursor = Cursors.Hand;
            btnBackToShop.FlatAppearance.BorderColor = Color.White;
            btnBackToShop.FlatAppearance.BorderSize = 2;
            btnBackToShop.FlatStyle = FlatStyle.Flat;
            btnBackToShop.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnBackToShop.ForeColor = Color.FromArgb(33, 66, 30);
            btnBackToShop.Location = new Point(160, 965);
            btnBackToShop.Name = "btnBackToShop";
            btnBackToShop.Size = new Size(340, 72);
            btnBackToShop.TabIndex = 2;
            btnBackToShop.Text = "Back to Shop";
            btnBackToShop.UseVisualStyleBackColor = false;
            btnBackToShop.Click += btnBackToShop_Click;
            // 
            // btnConfirmOrder
            // 
            btnConfirmOrder.BackColor = Color.FromArgb(33, 66, 30);
            btnConfirmOrder.Cursor = Cursors.Hand;
            btnConfirmOrder.FlatAppearance.BorderColor = Color.White;
            btnConfirmOrder.FlatAppearance.BorderSize = 2;
            btnConfirmOrder.FlatStyle = FlatStyle.Flat;
            btnConfirmOrder.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnConfirmOrder.ForeColor = Color.White;
            btnConfirmOrder.Location = new Point(1420, 965);
            btnConfirmOrder.Name = "btnConfirmOrder";
            btnConfirmOrder.Size = new Size(340, 72);
            btnConfirmOrder.TabIndex = 3;
            btnConfirmOrder.Text = "CONFIRM ORDER";
            btnConfirmOrder.UseVisualStyleBackColor = false;
            btnConfirmOrder.Click += btnConfirmOrder_Click;
            // 
            // CheckoutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 238, 194);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1920, 1061);
            Controls.Add(btnConfirmOrder);
            Controls.Add(btnBackToShop);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "CheckoutForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HatidAni";
            Load += CheckoutForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblCustomerAddress;
        private System.Windows.Forms.TextBox txtCustomerAddress;
        private System.Windows.Forms.Label lblContactNumber;
        private System.Windows.Forms.TextBox txtContactNumber;
        private System.Windows.Forms.Label lblPaymentTerm;
        private System.Windows.Forms.ComboBox cmbPaymentTerm;
        private System.Windows.Forms.Label lblSubtotalTitle;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblDeliveryFeeTitle;
        private System.Windows.Forms.Label lblDeliveryFeeValue;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblGrandTotalTitle;
        private System.Windows.Forms.Label lblGrandTotalValue;
        private System.Windows.Forms.Button btnBackToShop;
        private System.Windows.Forms.Button btnConfirmOrder;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}