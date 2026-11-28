namespace HatidAni
{
    partial class AdminProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminProfileForm));
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            buttonBack = new Button();
            labelTitle = new Label();
            panelCardLeft = new Panel();
            txtAccessHub = new TextBox();
            lblAccessHub = new Label();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            txtCurrentPassword = new TextBox();
            lblCurrentPassword = new Label();
            lblSection1 = new Label();
            txtDepartment = new TextBox();
            lblDepartment = new Label();
            txtAdminName = new TextBox();
            lblAdminName = new Label();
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
            pictureBox3.Location = new Point(23, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(248, 76);
            pictureBox3.TabIndex = 11;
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
            labelTitle.Location = new Point(-1, -1);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(436, 45);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "Admin Profile Management";
            // 
            // panelCardLeft
            // 
            panelCardLeft.BackColor = Color.FromArgb(248, 252, 245);
            panelCardLeft.BorderStyle = BorderStyle.FixedSingle;
            panelCardLeft.Controls.Add(labelTitle);
            panelCardLeft.Controls.Add(txtAccessHub);
            panelCardLeft.Controls.Add(lblAccessHub);
            panelCardLeft.Controls.Add(txtNewPassword);
            panelCardLeft.Controls.Add(lblNewPassword);
            panelCardLeft.Controls.Add(txtCurrentPassword);
            panelCardLeft.Controls.Add(lblCurrentPassword);
            panelCardLeft.Controls.Add(lblSection1);
            panelCardLeft.Controls.Add(txtDepartment);
            panelCardLeft.Controls.Add(lblDepartment);
            panelCardLeft.Controls.Add(txtAdminName);
            panelCardLeft.Controls.Add(lblAdminName);
            panelCardLeft.Controls.Add(pictureBoxAvatar);
            panelCardLeft.Location = new Point(120, 140);
            panelCardLeft.Name = "panelCardLeft";
            panelCardLeft.Size = new Size(800, 880);
            panelCardLeft.TabIndex = 1;
            // 
            // txtAccessHub
            // 
            txtAccessHub.BackColor = Color.FromArgb(253, 235, 215);
            txtAccessHub.BorderStyle = BorderStyle.FixedSingle;
            txtAccessHub.Font = new Font("Segoe UI", 24F);
            txtAccessHub.Location = new Point(50, 420);
            txtAccessHub.Name = "txtAccessHub";
            txtAccessHub.Size = new Size(700, 50);
            txtAccessHub.TabIndex = 13;
            txtAccessHub.Text = "14, Schlovic Dagestan";
            txtAccessHub.TextChanged += txtAccessHub_TextChanged;
            // 
            // lblAccessHub
            // 
            lblAccessHub.AutoSize = true;
            lblAccessHub.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAccessHub.ForeColor = Color.FromArgb(33, 66, 30);
            lblAccessHub.Location = new Point(50, 390);
            lblAccessHub.Name = "lblAccessHub";
            lblAccessHub.Size = new Size(70, 21);
            lblAccessHub.TabIndex = 12;
            lblAccessHub.Text = "Address";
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
            lblSection1.Location = new Point(50, 570);
            lblSection1.Name = "lblSection1";
            lblSection1.Size = new Size(222, 30);
            lblSection1.TabIndex = 7;
            lblSection1.Text = "SECURITY SETTINGS";
            // 
            // txtDepartment
            // 
            txtDepartment.BackColor = Color.FromArgb(253, 235, 215);
            txtDepartment.BorderStyle = BorderStyle.FixedSingle;
            txtDepartment.Font = new Font("Segoe UI", 24F);
            txtDepartment.Location = new Point(50, 335);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(700, 50);
            txtDepartment.TabIndex = 4;
            txtDepartment.Text = "System Operations & Logistics";
            txtDepartment.TextChanged += txtDepartment_TextChanged;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDepartment.ForeColor = Color.FromArgb(33, 66, 30);
            lblDepartment.Location = new Point(50, 305);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(157, 21);
            lblDepartment.TabIndex = 3;
            lblDepartment.Text = "Admin Department";
            // 
            // txtAdminName
            // 
            txtAdminName.BackColor = Color.FromArgb(253, 235, 215);
            txtAdminName.BorderStyle = BorderStyle.FixedSingle;
            txtAdminName.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            txtAdminName.Location = new Point(190, 150);
            txtAdminName.Name = "txtAdminName";
            txtAdminName.Size = new Size(560, 50);
            txtAdminName.TabIndex = 2;
            txtAdminName.Text = "Khabib Nurmagovedov";
            txtAdminName.TextChanged += txtAdminName_TextChanged;
            // 
            // lblAdminName
            // 
            lblAdminName.AutoSize = true;
            lblAdminName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAdminName.ForeColor = Color.FromArgb(33, 66, 30);
            lblAdminName.Location = new Point(190, 115);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(71, 25);
            lblAdminName.TabIndex = 1;
            lblAdminName.Text = "Admin";
            // 
            // pictureBoxAvatar
            // 
            pictureBoxAvatar.BackgroundImage = (Image)resources.GetObject("pictureBoxAvatar.BackgroundImage");
            pictureBoxAvatar.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxAvatar.Location = new Point(51, 80);
            pictureBoxAvatar.Name = "pictureBoxAvatar";
            pictureBoxAvatar.Size = new Size(120, 120);
            pictureBoxAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAvatar.TabIndex = 0;
            pictureBoxAvatar.TabStop = false;
            pictureBoxAvatar.Click += pictureBoxAvatar_Click;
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
            txtEmail.Text = "admin@hatidani.com";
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
            txtMobile.Text = "+63 900 000 0000";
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
            // AdminProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 238, 194);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1920, 1080);
            Controls.Add(buttonSave);
            Controls.Add(panelCardRight);
            Controls.Add(panelCardLeft);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "AdminProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HatidAni ";
            Load += AdminProfileForm_Load;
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
        private Label lblAdminName;
        private TextBox txtAdminName;
        private Label lblDepartment;
        private TextBox txtDepartment;
        private Label lblAccessHub;
        private TextBox txtAccessHub;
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