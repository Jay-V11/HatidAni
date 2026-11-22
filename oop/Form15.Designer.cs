using System.Drawing;
using System.Windows.Forms;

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
            lblOrderId = new Label();
            dgvPurchaseHistory = new DataGridView();
            btnBackToCheckout = new Button();
            btnViewOrderDetails = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlOrderCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseHistory).BeginInit();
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
            btnNavTracker.Text = "Purchase History";
            btnNavTracker.UseVisualStyleBackColor = false;
            // 
            // pnlOrderCard
            // 
            pnlOrderCard.BackColor = Color.FromArgb(252, 254, 250);
            pnlOrderCard.BorderStyle = BorderStyle.FixedSingle;
            pnlOrderCard.Controls.Add(dgvPurchaseHistory);
            pnlOrderCard.Controls.Add(lblOrderId);
            pnlOrderCard.Location = new Point(565, 180);
            pnlOrderCard.Name = "pnlOrderCard";
            pnlOrderCard.Size = new Size(1305, 765);
            pnlOrderCard.TabIndex = 5;
            // 
            // lblOrderId
            // 
            lblOrderId.AutoSize = true;
            lblOrderId.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblOrderId.ForeColor = Color.FromArgb(20, 30, 18);
            lblOrderId.Location = new Point(28, 22);
            lblOrderId.Name = "lblOrderId";
            lblOrderId.Size = new Size(340, 44);
            lblOrderId.TabIndex = 0;
            lblOrderId.Text = "PURCHASE HISTORY";
            // 
            // dgvPurchaseHistory
            // 
            dgvPurchaseHistory.Location = new Point(28, 82);
            dgvPurchaseHistory.Name = "dgvPurchaseHistory";
            dgvPurchaseHistory.Size = new Size(1248, 655);
            dgvPurchaseHistory.TabIndex = 1;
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
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnNavShop;
        private System.Windows.Forms.Button btnNavCheckout;
        private System.Windows.Forms.Button btnNavTracker;
        private System.Windows.Forms.Panel pnlOrderCard;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.DataGridView dgvPurchaseHistory;
        private System.Windows.Forms.Button btnBackToCheckout;
        private System.Windows.Forms.Button btnViewOrderDetails;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}