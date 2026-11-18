namespace HatidAni
{
    partial class FarmerProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FarmerProfileForm));
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            buttonBack = new Button();
            labelTitle = new Label();
            panelCardLeft = new Panel();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            txtCurrentPassword = new TextBox();
            lblCurrentPassword = new Label();
            lblSection1 = new Label();
            txtFarmLocation = new TextBox();
            lblFarmLocation = new Label();
            txtFarmName = new TextBox();
            lblFarmName = new Label();
            txtFarmerName = new TextBox();
            lblFarmerName = new Label();
            pictureBoxAvatar = new PictureBox();
            panelCardRight = new Panel();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtMobile = new TextBox();
            lblMobile = new Label();
            lblSection2 = new Label();
            buttonSave = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panelCardLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar).BeginInit();
            panelCardRight.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 250, 238);
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(buttonBack);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1920, 100);
            panel1.TabIndex = 0;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.Location = new Point(21, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(248, 76);
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // buttonBack
            // 
            buttonBack.BackColor = Color.FromArgb(232, 245, 224);
            buttonBack.Cursor = Cursors.Hand;
            buttonBack.FlatAppearance.BorderColor = Color.FromArgb(33, 66, 30);
            buttonBack.FlatAppearance.BorderSize = 2;
            buttonBack.FlatStyle = FlatStyle.Flat;
            buttonBack.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            buttonBack.ForeColor = Color.FromArgb(33, 66, 30);
            buttonBack.Location = new Point(1720, 24);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(160, 52);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += buttonBack_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(33, 66, 30);
            labelTitle.Location = new Point(-1, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(441, 45);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "Farmer Profile Management";
            // 
            // panelCardLeft
            // 
            panelCardLeft.BackColor = Color.FromArgb(248, 252, 245);
            panelCardLeft.BorderStyle = BorderStyle.FixedSingle;
            panelCardLeft.Controls.Add(labelTitle);
            panelCardLeft.Controls.Add(txtNewPassword);
            panelCardLeft.Controls.Add(lblNewPassword);
            panelCardLeft.Controls.Add(txtCurrentPassword);
            panelCardLeft.Controls.Add(lblCurrentPassword);
            panelCardLeft.Controls.Add(lblSection1);
            panelCardLeft.Controls.Add(txtFarmLocation);
            panelCardLeft.Controls.Add(lblFarmLocation);
            panelCardLeft.Controls.Add(txtFarmName);
            panelCardLeft.Controls.Add(lblFarmName);
            panelCardLeft.Controls.Add(txtFarmerName);
            panelCardLeft.Controls.Add(lblFarmerName);
            panelCardLeft.Controls.Add(pictureBoxAvatar);
            panelCardLeft.Location = new Point(120, 140);
            panelCardLeft.Name = "panelCardLeft";
            panelCardLeft.Size = new Size(800, 880);
            panelCardLeft.TabIndex = 1;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.FromArgb(253, 235, 215);
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Segoe UI", 24F);
            txtNewPassword.Location = new Point(50, 755);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(700, 50);
            txtNewPassword.TabIndex = 11;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNewPassword.ForeColor = Color.FromArgb(33, 66, 30);
            lblNewPassword.Location = new Point(50, 725);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(121, 21);
            lblNewPassword.TabIndex = 10;
            lblNewPassword.Text = "New Password";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BackColor = Color.FromArgb(253, 235, 215);
            txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentPassword.Font = new Font("Segoe UI", 24F);
            txtCurrentPassword.Location = new Point(50, 660);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(700, 50);
            txtCurrentPassword.TabIndex = 9;
            txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // lblCurrentPassword
            // 
            lblCurrentPassword.AutoSize = true;
            lblCurrentPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentPassword.ForeColor = Color.FromArgb(33, 66, 30);
            lblCurrentPassword.Location = new Point(50, 630);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.Size = new Size(143, 21);
            lblCurrentPassword.TabIndex = 8;
            lblCurrentPassword.Text = "Current Password";
            // 
            // lblSection1
            // 
            lblSection1.AutoSize = true;
            lblSection1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSection1.ForeColor = Color.FromArgb(33, 66, 30);
            lblSection1.Location = new Point(50, 580);
            lblSection1.Name = "lblSection1";
            lblSection1.Size = new Size(222, 30);
            lblSection1.TabIndex = 7;
            lblSection1.Text = "SECURITY SETTINGS";
            // 
            // txtFarmLocation
            // 
            txtFarmLocation.BackColor = Color.FromArgb(253, 235, 215);
            txtFarmLocation.BorderStyle = BorderStyle.FixedSingle;
            txtFarmLocation.Font = new Font("Segoe UI", 24F);
            txtFarmLocation.Location = new Point(50, 500);
            txtFarmLocation.Name = "txtFarmLocation";
            txtFarmLocation.Size = new Size(700, 50);
            txtFarmLocation.TabIndex = 6;
            txtFarmLocation.Text = "14 Santiago St. Valenzuela City";
            txtFarmLocation.TextChanged += txtFarmLocation_TextChanged;
            // 
            // lblFarmLocation
            // 
            lblFarmLocation.AutoSize = true;
            lblFarmLocation.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFarmLocation.ForeColor = Color.FromArgb(33, 66, 30);
            lblFarmLocation.Location = new Point(50, 470);
            lblFarmLocation.Name = "lblFarmLocation";
            lblFarmLocation.Size = new Size(141, 21);
            lblFarmLocation.TabIndex = 5;
            lblFarmLocation.Text = "Primary Location";
            // 
            // txtFarmName
            // 
            txtFarmName.BackColor = Color.FromArgb(253, 235, 215);
            txtFarmName.BorderStyle = BorderStyle.FixedSingle;
            txtFarmName.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFarmName.Location = new Point(50, 405);
            txtFarmName.Name = "txtFarmName";
            txtFarmName.Size = new Size(700, 50);
            txtFarmName.TabIndex = 4;
            txtFarmName.Text = "Austria Family Farm";
            // 
            // lblFarmName
            // 
            lblFarmName.AutoSize = true;
            lblFarmName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFarmName.ForeColor = Color.FromArgb(33, 66, 30);
            lblFarmName.Location = new Point(50, 375);
            lblFarmName.Name = "lblFarmName";
            lblFarmName.Size = new Size(170, 21);
            lblFarmName.TabIndex = 3;
            lblFarmName.Text = "Farm/Business Name";
            // 
            // txtFarmerName
            // 
            txtFarmerName.BackColor = Color.FromArgb(253, 235, 215);
            txtFarmerName.BorderStyle = BorderStyle.FixedSingle;
            txtFarmerName.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFarmerName.Location = new Point(190, 150);
            txtFarmerName.Name = "txtFarmerName";
            txtFarmerName.Size = new Size(560, 50);
            txtFarmerName.TabIndex = 2;
            txtFarmerName.Text = "Jobert Austria";
            txtFarmerName.TextChanged += txtFarmerName_TextChanged;
            // 
            // lblFarmerName
            // 
            lblFarmerName.AutoSize = true;
            lblFarmerName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFarmerName.ForeColor = Color.FromArgb(33, 66, 30);
            lblFarmerName.Location = new Point(190, 115);
            lblFarmerName.Name = "lblFarmerName";
            lblFarmerName.Size = new Size(138, 25);
            lblFarmerName.TabIndex = 1;
            lblFarmerName.Text = "Jobert Austria";
            // 
            // pictureBoxAvatar
            // 
            pictureBoxAvatar.BackgroundImage = (Image)resources.GetObject("pictureBoxAvatar.BackgroundImage");
            pictureBoxAvatar.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxAvatar.Location = new Point(50, 80);
            pictureBoxAvatar.Name = "pictureBoxAvatar";
            pictureBoxAvatar.Size = new Size(120, 120);
            pictureBoxAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAvatar.TabIndex = 0;
            pictureBoxAvatar.TabStop = false;
            // 
            // panelCardRight
            // 
            panelCardRight.BackColor = Color.FromArgb(248, 252, 245);
            panelCardRight.BorderStyle = BorderStyle.FixedSingle;
            panelCardRight.Controls.Add(txtEmail);
            panelCardRight.Controls.Add(lblEmail);
            panelCardRight.Controls.Add(txtMobile);
            panelCardRight.Controls.Add(lblMobile);
            panelCardRight.Controls.Add(lblSection2);
            panelCardRight.Location = new Point(1000, 140);
            panelCardRight.Name = "panelCardRight";
            panelCardRight.Size = new Size(800, 680);
            panelCardRight.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(253, 235, 215);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 24F);
            txtEmail.Location = new Point(50, 230);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(700, 50);
            txtEmail.TabIndex = 8;
            txtEmail.Text = "austriajobert@gmail.com";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(33, 66, 30);
            lblEmail.Location = new Point(50, 200);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(134, 21);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "EMAIL ADDRESS";
            // 
            // txtMobile
            // 
            txtMobile.BackColor = Color.FromArgb(253, 235, 215);
            txtMobile.BorderStyle = BorderStyle.FixedSingle;
            txtMobile.Font = new Font("Segoe UI", 24F);
            txtMobile.Location = new Point(50, 130);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(700, 50);
            txtMobile.TabIndex = 6;
            txtMobile.Text = "+63 922-351-3455";
            // 
            // lblMobile
            // 
            lblMobile.AutoSize = true;
            lblMobile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMobile.ForeColor = Color.FromArgb(33, 66, 30);
            lblMobile.Location = new Point(50, 100);
            lblMobile.Name = "lblMobile";
            lblMobile.Size = new Size(142, 21);
            lblMobile.TabIndex = 5;
            lblMobile.Text = "MOBILE NUMBER";
            // 
            // lblSection2
            // 
            lblSection2.AutoSize = true;
            lblSection2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSection2.ForeColor = Color.FromArgb(33, 66, 30);
            lblSection2.Location = new Point(50, 45);
            lblSection2.Name = "lblSection2";
            lblSection2.Size = new Size(223, 30);
            lblSection2.TabIndex = 4;
            lblSection2.Text = "Contact Information";
            // 
            // buttonSave
            // 
            buttonSave.BackColor = Color.FromArgb(33, 66, 30);
            buttonSave.Cursor = Cursors.Hand;
            buttonSave.FlatAppearance.BorderSize = 0;
            buttonSave.FlatStyle = FlatStyle.Flat;
            buttonSave.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            buttonSave.ForeColor = Color.White;
            buttonSave.Location = new Point(1400, 860);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(400, 72);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "SAVE CHANGES";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;
            // 
            // FarmerProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 238, 194);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1920, 1061);
            Controls.Add(buttonSave);
            Controls.Add(panelCardRight);
            Controls.Add(panelCardLeft);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FarmerProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HatidAni ";
            Load += FarmerProfileForm_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panelCardLeft.ResumeLayout(false);
            panelCardLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar).EndInit();
            panelCardRight.ResumeLayout(false);
            panelCardRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonBack;
        private Label labelTitle;
        private Panel panelCardLeft;
        private PictureBox pictureBoxAvatar;
        private Label lblFarmerName;
        private TextBox txtFarmerName;
        private Label lblFarmName;
        private TextBox txtFarmName;
        private Label lblFarmLocation;
        private TextBox txtFarmLocation;
        private Label lblSection1;
        private Label lblCurrentPassword;
        private TextBox txtCurrentPassword;
        private Label lblNewPassword;
        private TextBox txtNewPassword;
        private Panel panelCardRight;
        private Label lblSection2;
        private Label lblMobile;
        private TextBox txtMobile;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button buttonSave;
        private PictureBox pictureBox3;
    }
}