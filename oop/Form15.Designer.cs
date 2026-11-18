namespace HatidAni
{
    partial class DeliveryTrackerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeliveryTrackerForm));
            pnlHeader = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            btnNavShop = new Button();
            btnNavCheckout = new Button();
            btnNavTracker = new Button();
            pnlOrderCard = new Panel();
            txtMilestonesLog = new RichTextBox();
            lblLogSubheader = new Label();
            lblMilestonesHeader = new Label();
            lblPaymentVal = new Label();
            lblPaymentTitle = new Label();
            lblContactVal = new Label();
            lblContactTitle = new Label();
            lblAddressVal = new Label();
            lblAddressTitle = new Label();
            lblCustNameVal = new Label();
            lblCustNameTitle = new Label();
            lblEstDeliveryVal = new Label();
            lblEstDeliveryTitle = new Label();
            lblLastUpdatedVal = new Label();
            lblLastUpdatedTitle = new Label();
            lblOrderStatusVal = new Label();
            lblOrderStatusTitle = new Label();
            lblOrderId = new Label();
            btnBackToCheckout = new Button();
            btnViewOrderDetails = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlOrderCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(245, 250, 238);
            pnlHeader.BackgroundImage = (Image)resources.GetObject("pnlHeader.BackgroundImage");
            pnlHeader.Controls.Add(pictureBox2);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1920, 112);
            pnlHeader.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(452, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(965, 171);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(36, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(277, 76);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // btnNavShop
            // 
            btnNavShop.BackColor = Color.FromArgb(33, 66, 30);
            btnNavShop.Cursor = Cursors.Hand;
            btnNavShop.FlatAppearance.BorderSize = 0;
            btnNavShop.FlatStyle = FlatStyle.Flat;
            btnNavShop.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnNavShop.ForeColor = Color.White;
            btnNavShop.Location = new Point(565, 118);
            btnNavShop.Name = "btnNavShop";
            btnNavShop.Size = new Size(155, 44);
            btnNavShop.TabIndex = 2;
            btnNavShop.Text = "Shop";
            btnNavShop.UseVisualStyleBackColor = false;
            btnNavShop.Click += btnNavShop_Click;
            // 
            // btnNavCheckout
            // 
            btnNavCheckout.BackColor = Color.FromArgb(33, 66, 30);
            btnNavCheckout.Cursor = Cursors.Hand;
            btnNavCheckout.FlatAppearance.BorderSize = 0;
            btnNavCheckout.FlatStyle = FlatStyle.Flat;
            btnNavCheckout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnNavCheckout.ForeColor = Color.White;
            btnNavCheckout.Location = new Point(740, 118);
            btnNavCheckout.Name = "btnNavCheckout";
            btnNavCheckout.Size = new Size(175, 44);
            btnNavCheckout.TabIndex = 3;
            btnNavCheckout.Text = "Checkout";
            btnNavCheckout.UseVisualStyleBackColor = false;
            btnNavCheckout.Click += btnBackToCheckout_Click;
            // 
            // btnNavTracker
            // 
            btnNavTracker.BackColor = Color.FromArgb(54, 102, 46);
            btnNavTracker.Cursor = Cursors.Hand;
            btnNavTracker.FlatAppearance.BorderColor = Color.FromArgb(220, 240, 200);
            btnNavTracker.FlatAppearance.BorderSize = 2;
            btnNavTracker.FlatStyle = FlatStyle.Flat;
            btnNavTracker.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnNavTracker.ForeColor = Color.White;
            btnNavTracker.Location = new Point(934, 118);
            btnNavTracker.Name = "btnNavTracker";
            btnNavTracker.Size = new Size(235, 44);
            btnNavTracker.TabIndex = 4;
            btnNavTracker.Text = "Delivery Tracker";
            btnNavTracker.UseVisualStyleBackColor = false;
            // 
            // pnlOrderCard
            // 
            pnlOrderCard.BackColor = Color.FromArgb(252, 254, 250);
            pnlOrderCard.BorderStyle = BorderStyle.FixedSingle;
            pnlOrderCard.Controls.Add(txtMilestonesLog);
            pnlOrderCard.Controls.Add(lblLogSubheader);
            pnlOrderCard.Controls.Add(lblMilestonesHeader);
            pnlOrderCard.Controls.Add(lblPaymentVal);
            pnlOrderCard.Controls.Add(lblPaymentTitle);
            pnlOrderCard.Controls.Add(lblContactVal);
            pnlOrderCard.Controls.Add(lblContactTitle);
            pnlOrderCard.Controls.Add(lblAddressVal);
            pnlOrderCard.Controls.Add(lblAddressTitle);
            pnlOrderCard.Controls.Add(lblCustNameVal);
            pnlOrderCard.Controls.Add(lblCustNameTitle);
            pnlOrderCard.Controls.Add(lblEstDeliveryVal);
            pnlOrderCard.Controls.Add(lblEstDeliveryTitle);
            pnlOrderCard.Controls.Add(lblLastUpdatedVal);
            pnlOrderCard.Controls.Add(lblLastUpdatedTitle);
            pnlOrderCard.Controls.Add(lblOrderStatusVal);
            pnlOrderCard.Controls.Add(lblOrderStatusTitle);
            pnlOrderCard.Controls.Add(lblOrderId);
            pnlOrderCard.Location = new Point(565, 180);
            pnlOrderCard.Name = "pnlOrderCard";
            pnlOrderCard.Size = new Size(1305, 765);
            pnlOrderCard.TabIndex = 5;
            // 
            // txtMilestonesLog
            // 
            txtMilestonesLog.BackColor = Color.FromArgb(248, 252, 245);
            txtMilestonesLog.BorderStyle = BorderStyle.None;
            txtMilestonesLog.Font = new Font("Segoe UI", 13.5F);
            txtMilestonesLog.ForeColor = Color.FromArgb(30, 35, 30);
            txtMilestonesLog.Location = new Point(38, 462);
            txtMilestonesLog.Name = "txtMilestonesLog";
            txtMilestonesLog.ReadOnly = true;
            txtMilestonesLog.Size = new Size(1230, 270);
            txtMilestonesLog.TabIndex = 17;
            txtMilestonesLog.Text = resources.GetString("txtMilestonesLog.Text");
            // 
            // lblLogSubheader
            // 
            lblLogSubheader.AutoSize = true;
            lblLogSubheader.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblLogSubheader.Location = new Point(34, 426);
            lblLogSubheader.Name = "lblLogSubheader";
            lblLogSubheader.Size = new Size(70, 28);
            lblLogSubheader.TabIndex = 16;
            lblLogSubheader.Text = "[LOG]:";
            // 
            // lblMilestonesHeader
            // 
            lblMilestonesHeader.AutoSize = true;
            lblMilestonesHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMilestonesHeader.ForeColor = Color.FromArgb(33, 66, 30);
            lblMilestonesHeader.Location = new Point(34, 390);
            lblMilestonesHeader.Name = "lblMilestonesHeader";
            lblMilestonesHeader.Size = new Size(201, 30);
            lblMilestonesHeader.TabIndex = 15;
            lblMilestonesHeader.Text = "LOG & MILESTONES";
            // 
            // lblPaymentVal
            // 
            lblPaymentVal.AutoSize = true;
            lblPaymentVal.Font = new Font("Segoe UI", 14.5F);
            lblPaymentVal.Location = new Point(236, 326);
            lblPaymentVal.Name = "lblPaymentVal";
            lblPaymentVal.Size = new Size(67, 28);
            lblPaymentVal.TabIndex = 14;
            lblPaymentVal.Text = "GCash";
            // 
            // lblPaymentTitle
            // 
            lblPaymentTitle.AutoSize = true;
            lblPaymentTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblPaymentTitle.Location = new Point(34, 326);
            lblPaymentTitle.Name = "lblPaymentTitle";
            lblPaymentTitle.Size = new Size(194, 28);
            lblPaymentTitle.TabIndex = 13;
            lblPaymentTitle.Text = "[Payment Method]:";
            // 
            // lblContactVal
            // 
            lblContactVal.AutoSize = true;
            lblContactVal.Font = new Font("Segoe UI", 14.5F);
            lblContactVal.Location = new Point(234, 288);
            lblContactVal.Name = "lblContactVal";
            lblContactVal.Size = new Size(173, 28);
            lblContactVal.TabIndex = 12;
            lblContactVal.Text = "+63 917 555 0101";
            // 
            // lblContactTitle
            // 
            lblContactTitle.AutoSize = true;
            lblContactTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblContactTitle.Location = new Point(34, 288);
            lblContactTitle.Name = "lblContactTitle";
            lblContactTitle.Size = new Size(187, 28);
            lblContactTitle.TabIndex = 11;
            lblContactTitle.Text = "[Contact Number]:";
            // 
            // lblAddressVal
            // 
            lblAddressVal.AutoSize = true;
            lblAddressVal.Font = new Font("Segoe UI", 14.5F);
            lblAddressVal.Location = new Point(236, 250);
            lblAddressVal.Name = "lblAddressVal";
            lblAddressVal.Size = new Size(524, 28);
            lblAddressVal.TabIndex = 10;
            lblAddressVal.Text = "Unit 3, 123 Kalayaan Ave, Quezon City, Metro Manila, 1100";
            // 
            // lblAddressTitle
            // 
            lblAddressTitle.AutoSize = true;
            lblAddressTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblAddressTitle.Location = new Point(34, 250);
            lblAddressTitle.Name = "lblAddressTitle";
            lblAddressTitle.Size = new Size(192, 28);
            lblAddressTitle.TabIndex = 9;
            lblAddressTitle.Text = "[Delivery Address]:";
            // 
            // lblCustNameVal
            // 
            lblCustNameVal.AutoSize = true;
            lblCustNameVal.Font = new Font("Segoe UI", 14.5F);
            lblCustNameVal.Location = new Point(228, 212);
            lblCustNameVal.Name = "lblCustNameVal";
            lblCustNameVal.Size = new Size(132, 28);
            lblCustNameVal.TabIndex = 8;
            lblCustNameVal.Text = "Tobias Panget";
            // 
            // lblCustNameTitle
            // 
            lblCustNameTitle.AutoSize = true;
            lblCustNameTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblCustNameTitle.Location = new Point(34, 212);
            lblCustNameTitle.Name = "lblCustNameTitle";
            lblCustNameTitle.Size = new Size(183, 28);
            lblCustNameTitle.TabIndex = 7;
            lblCustNameTitle.Text = "[Customer Name]:";
            // 
            // lblEstDeliveryVal
            // 
            lblEstDeliveryVal.AutoSize = true;
            lblEstDeliveryVal.Font = new Font("Segoe UI", 14.5F);
            lblEstDeliveryVal.Location = new Point(255, 174);
            lblEstDeliveryVal.Name = "lblEstDeliveryVal";
            lblEstDeliveryVal.Size = new Size(278, 28);
            lblEstDeliveryVal.TabIndex = 6;
            lblEstDeliveryVal.Text = "November 18, 2026 (Morning)";
            // 
            // lblEstDeliveryTitle
            // 
            lblEstDeliveryTitle.AutoSize = true;
            lblEstDeliveryTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblEstDeliveryTitle.Location = new Point(34, 174);
            lblEstDeliveryTitle.Name = "lblEstDeliveryTitle";
            lblEstDeliveryTitle.Size = new Size(211, 28);
            lblEstDeliveryTitle.TabIndex = 5;
            lblEstDeliveryTitle.Text = "[Estimated Delivery]:";
            // 
            // lblLastUpdatedVal
            // 
            lblLastUpdatedVal.AutoSize = true;
            lblLastUpdatedVal.Font = new Font("Segoe UI", 14.5F);
            lblLastUpdatedVal.Location = new Point(205, 136);
            lblLastUpdatedVal.Name = "lblLastUpdatedVal";
            lblLastUpdatedVal.Size = new Size(232, 28);
            lblLastUpdatedVal.TabIndex = 4;
            lblLastUpdatedVal.Text = "2026-11-17 15:22:00 PST";
            // 
            // lblLastUpdatedTitle
            // 
            lblLastUpdatedTitle.AutoSize = true;
            lblLastUpdatedTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblLastUpdatedTitle.Location = new Point(34, 136);
            lblLastUpdatedTitle.Name = "lblLastUpdatedTitle";
            lblLastUpdatedTitle.Size = new Size(155, 28);
            lblLastUpdatedTitle.TabIndex = 3;
            lblLastUpdatedTitle.Text = "[Last Updated]:";
            // 
            // lblOrderStatusVal
            // 
            lblOrderStatusVal.AutoSize = true;
            lblOrderStatusVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblOrderStatusVal.ForeColor = Color.FromArgb(33, 110, 45);
            lblOrderStatusVal.Location = new Point(200, 98);
            lblOrderStatusVal.Name = "lblOrderStatusVal";
            lblOrderStatusVal.Size = new Size(100, 28);
            lblOrderStatusVal.TabIndex = 2;
            lblOrderStatusVal.Text = "In Transit";
            // 
            // lblOrderStatusTitle
            // 
            lblOrderStatusTitle.AutoSize = true;
            lblOrderStatusTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblOrderStatusTitle.ForeColor = Color.Black;
            lblOrderStatusTitle.Location = new Point(34, 98);
            lblOrderStatusTitle.Name = "lblOrderStatusTitle";
            lblOrderStatusTitle.Size = new Size(150, 28);
            lblOrderStatusTitle.TabIndex = 1;
            lblOrderStatusTitle.Text = "[Order Status]:";
            // 
            // lblOrderId
            // 
            lblOrderId.AutoSize = true;
            lblOrderId.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblOrderId.ForeColor = Color.FromArgb(20, 30, 18);
            lblOrderId.Location = new Point(130, 26);
            lblOrderId.Name = "lblOrderId";
            lblOrderId.Size = new Size(391, 47);
            lblOrderId.TabIndex = 0;
            lblOrderId.Text = "ORDER ID: #HA-10235";
            // 
            // btnBackToCheckout
            // 
            btnBackToCheckout.BackColor = Color.FromArgb(224, 246, 204);
            btnBackToCheckout.Cursor = Cursors.Hand;
            btnBackToCheckout.FlatAppearance.BorderColor = Color.FromArgb(33, 66, 30);
            btnBackToCheckout.FlatAppearance.BorderSize = 2;
            btnBackToCheckout.FlatStyle = FlatStyle.Flat;
            btnBackToCheckout.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnBackToCheckout.ForeColor = Color.FromArgb(33, 66, 30);
            btnBackToCheckout.Location = new Point(1225, 965);
            btnBackToCheckout.Name = "btnBackToCheckout";
            btnBackToCheckout.Size = new Size(310, 68);
            btnBackToCheckout.TabIndex = 6;
            btnBackToCheckout.Text = "Back to Checkout";
            btnBackToCheckout.UseVisualStyleBackColor = false;
            btnBackToCheckout.Click += btnBackToCheckout_Click;
            // 
            // btnViewOrderDetails
            // 
            btnViewOrderDetails.BackColor = Color.FromArgb(33, 66, 30);
            btnViewOrderDetails.Cursor = Cursors.Hand;
            btnViewOrderDetails.FlatAppearance.BorderColor = Color.White;
            btnViewOrderDetails.FlatAppearance.BorderSize = 2;
            btnViewOrderDetails.FlatStyle = FlatStyle.Flat;
            btnViewOrderDetails.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnViewOrderDetails.ForeColor = Color.White;
            btnViewOrderDetails.Location = new Point(1555, 965);
            btnViewOrderDetails.Name = "btnViewOrderDetails";
            btnViewOrderDetails.Size = new Size(315, 68);
            btnViewOrderDetails.TabIndex = 7;
            btnViewOrderDetails.Text = "View Order Details";
            btnViewOrderDetails.UseVisualStyleBackColor = false;
            btnViewOrderDetails.Click += btnViewOrderDetails_Click;
            // 
            // DeliveryTrackerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 238, 194);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1920, 1061);
            Controls.Add(btnViewOrderDetails);
            Controls.Add(btnBackToCheckout);
            Controls.Add(pnlOrderCard);
            Controls.Add(btnNavTracker);
            Controls.Add(btnNavCheckout);
            Controls.Add(btnNavShop);
            Controls.Add(pnlHeader);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "DeliveryTrackerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HatidAni ";
            Load += DeliveryTrackerForm_Load;
            pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlOrderCard.ResumeLayout(false);
            pnlOrderCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnNavHome;
        private System.Windows.Forms.Button btnNavShop;
        private System.Windows.Forms.Button btnNavCheckout;
        private System.Windows.Forms.Button btnNavTracker;
        private System.Windows.Forms.Panel pnlOrderCard;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.Label lblOrderStatusTitle;
        private System.Windows.Forms.Label lblOrderStatusVal;
        private System.Windows.Forms.Label lblLastUpdatedTitle;
        private System.Windows.Forms.Label lblLastUpdatedVal;
        private System.Windows.Forms.Label lblEstDeliveryTitle;
        private System.Windows.Forms.Label lblEstDeliveryVal;
        private System.Windows.Forms.Label lblCustNameTitle;
        private System.Windows.Forms.Label lblCustNameVal;
        private System.Windows.Forms.Label lblAddressTitle;
        private System.Windows.Forms.Label lblAddressVal;
        private System.Windows.Forms.Label lblContactTitle;
        private System.Windows.Forms.Label lblContactVal;
        private System.Windows.Forms.Label lblPaymentTitle;
        private System.Windows.Forms.Label lblPaymentVal;
        private System.Windows.Forms.Label lblMilestonesHeader;
        private System.Windows.Forms.Label lblLogSubheader;
        private System.Windows.Forms.RichTextBox txtMilestonesLog;
        private System.Windows.Forms.Button btnBackToCheckout;
        private System.Windows.Forms.Button btnViewOrderDetails;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}