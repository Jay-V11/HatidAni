namespace WinFormsApp1
{
    partial class Form12
    {
        private System.ComponentModel.IContainer components = null;

      
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;

        
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;

       
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboBox4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView dataGridView2;

       
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox comboBox5;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dataGridView3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form12));
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            button6 = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            numericUpDown1 = new NumericUpDown();
            label5 = new Label();
            comboBox2 = new ComboBox();
            label4 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            tabPage2 = new TabPage();
            dataGridView2 = new DataGridView();
            groupBox2 = new GroupBox();
            button4 = new Button();
            button3 = new Button();
            comboBox4 = new ComboBox();
            label9 = new Label();
            numericUpDown2 = new NumericUpDown();
            label8 = new Label();
            comboBox3 = new ComboBox();
            label7 = new Label();
            textBox2 = new TextBox();
            label6 = new Label();
            tabPage3 = new TabPage();
            dataGridView3 = new DataGridView();
            panel2 = new Panel();
            button5 = new Button();
            comboBox5 = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            button7 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(248, 250, 246);
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(pictureBox2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1904, 81);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(294, 81);
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // button6
            // 
            button6.BackgroundImage = (Image)resources.GetObject("button6.BackgroundImage");
            button6.BackgroundImageLayout = ImageLayout.Stretch;
            button6.Location = new Point(1779, 87);
            button6.Name = "button6";
            button6.Size = new Size(111, 38);
            button6.TabIndex = 0;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Font = new Font("Segoe UI", 11F);
            tabControl1.Location = new Point(0, 131);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1904, 874);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.BackgroundImage = (Image)resources.GetObject("tabPage1.BackgroundImage");
            tabPage1.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(10);
            tabPage1.Size = new Size(1896, 841);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "1. Dispatch Allocation";
            tabPage1.Click += tabPage1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.OldLace;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(10, 145);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1876, 686);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            groupBox1.Location = new Point(10, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1876, 135);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Create Dispatch Allocation";
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F);
            button2.Location = new Point(1280, 82);
            button2.Name = "button2";
            button2.Size = new Size(110, 38);
            button2.TabIndex = 0;
            button2.Text = "Clear";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(46, 125, 50);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1120, 82);
            button1.Name = "button1";
            button1.Size = new Size(150, 38);
            button1.TabIndex = 1;
            button1.Text = "Allocate Dispatch";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // numericUpDown1
            // 
            numericUpDown1.DecimalPlaces = 2;
            numericUpDown1.Font = new Font("Segoe UI", 10F);
            numericUpDown1.Location = new Point(1250, 39);
            numericUpDown1.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(140, 25);
            numericUpDown1.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(1160, 42);
            label5.Name = "label5";
            label5.Size = new Size(82, 19);
            label5.TabIndex = 3;
            label5.Text = "Weight (kg):";
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 10F);
            comboBox2.Location = new Point(830, 39);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(310, 25);
            comboBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(715, 42);
            label4.Name = "label4";
            label4.Size = new Size(110, 19);
            label4.TabIndex = 5;
            label4.Text = "Approved Batch:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 10F);
            comboBox1.Location = new Point(375, 39);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(320, 25);
            comboBox1.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(255, 42);
            label3.Name = "label3";
            label3.Size = new Size(113, 19);
            label3.TabIndex = 7;
            label3.Text = "Vendor Preorder:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(115, 39);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(120, 25);
            textBox1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(20, 42);
            label2.Name = "label2";
            label2.Size = new Size(90, 19);
            label2.TabIndex = 9;
            label2.Text = "Allocation ID:";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(10);
            tabPage2.Size = new Size(1896, 841);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "2. Quality Inspection";
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(10, 145);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(1876, 686);
            dataGridView2.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(comboBox4);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(numericUpDown2);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(comboBox3);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(label6);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            groupBox2.Location = new Point(10, 10);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1876, 135);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Inspect Harvest Batch";
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(198, 40, 40);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(1155, 82);
            button4.Name = "button4";
            button4.Size = new Size(120, 38);
            button4.TabIndex = 0;
            button4.Text = "Reject Batch";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(46, 125, 50);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(1015, 82);
            button3.Name = "button3";
            button3.Size = new Size(130, 38);
            button3.TabIndex = 1;
            button3.Text = "Approve Batch";
            button3.UseVisualStyleBackColor = false;
            // 
            // comboBox4
            // 
            comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox4.Font = new Font("Segoe UI", 10F);
            comboBox4.Items.AddRange(new object[] { "Grade A", "Grade B", "Grade C", "Rejected" });
            comboBox4.Location = new Point(1115, 39);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(160, 25);
            comboBox4.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(1000, 42);
            label9.Name = "label9";
            label9.Size = new Size(108, 19);
            label9.TabIndex = 3;
            label9.Text = "Assigned Grade:";
            // 
            // numericUpDown2
            // 
            numericUpDown2.Font = new Font("Segoe UI", 10F);
            numericUpDown2.Location = new Point(890, 39);
            numericUpDown2.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(90, 25);
            numericUpDown2.TabIndex = 4;
            numericUpDown2.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(750, 42);
            label8.Name = "label8";
            label8.Size = new Size(135, 19);
            label8.TabIndex = 5;
            label8.Text = "Visual Score (1-100):";
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Font = new Font("Segoe UI", 10F);
            comboBox3.Location = new Point(390, 39);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(340, 25);
            comboBox3.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(260, 42);
            label7.Name = "label7";
            label7.Size = new Size(124, 19);
            label7.TabIndex = 7;
            label7.Text = "Pending Inventory:";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(120, 39);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(120, 25);
            textBox2.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(20, 42);
            label6.Name = "label6";
            label6.Size = new Size(93, 19);
            label6.TabIndex = 9;
            label6.Text = "Inspection ID:";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.White;
            tabPage3.BackgroundImage = (Image)resources.GetObject("tabPage3.BackgroundImage");
            tabPage3.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage3.Controls.Add(dataGridView3);
            tabPage3.Controls.Add(panel2);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(10);
            tabPage3.Size = new Size(1896, 841);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "3. Farmer Payout History";
            // 
            // dataGridView3
            // 
            dataGridView3.BackgroundColor = Color.Ivory;
            dataGridView3.Dock = DockStyle.Fill;
            dataGridView3.Location = new Point(10, 100);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.Size = new Size(1876, 731);
            dataGridView3.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(240, 245, 238);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(comboBox5);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(10, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(1876, 90);
            panel2.TabIndex = 1;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(46, 125, 50);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(920, 25);
            button5.Name = "button5";
            button5.Size = new Size(220, 40);
            button5.TabIndex = 0;
            button5.Text = "Release Selected Payout";
            button5.UseVisualStyleBackColor = false;
            // 
            // comboBox5
            // 
            comboBox5.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox5.Font = new Font("Segoe UI", 10F);
            comboBox5.Items.AddRange(new object[] { "All", "Pending", "Paid" });
            comboBox5.Location = new Point(730, 30);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(150, 25);
            comboBox5.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(640, 33);
            label12.Name = "label12";
            label12.Size = new Size(84, 19);
            label12.TabIndex = 2;
            label12.Text = "Filter Status:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(211, 84, 0);
            label11.Location = new Point(320, 30);
            label11.Name = "label11";
            label11.Size = new Size(188, 21);
            label11.TabIndex = 3;
            label11.Text = "Pending Payouts: ₱0.00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(46, 125, 50);
            label10.Location = new Point(25, 30);
            label10.Name = "label10";
            label10.Size = new Size(169, 21);
            label10.TabIndex = 4;
            label10.Text = "Total Released: ₱0.00";
            // 
            // button7
            // 
            button7.BackgroundImage = (Image)resources.GetObject("button7.BackgroundImage");
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(1644, 87);
            button7.Name = "button7";
            button7.Size = new Size(111, 38);
            button7.TabIndex = 10;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // Form12
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1904, 1041);
            Controls.Add(button6);
            Controls.Add(tabControl1);
            Controls.Add(button7);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form12";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HatidAni";
            WindowState = FormWindowState.Maximized;
            Load += Form12_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        private Button button6;
        private Button button7;
        private PictureBox pictureBox2;
    }
}