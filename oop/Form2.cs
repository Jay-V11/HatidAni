using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace oop
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form2));
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            linkLabel1 = new LinkLabel();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(220, 206, 163);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(1100, 401);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(396, 20);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(220, 206, 163);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Location = new Point(1100, 471);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(396, 20);
            textBox2.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(1088, 675);
            button1.Name = "button1";
            button1.Size = new Size(257, 57);
            button1.TabIndex = 2;
            button1.Text = "LOGIN";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.DarkGray;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.DisabledLinkColor = Color.White;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(1145, 618);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(132, 20);
            linkLabel1.TabIndex = 3;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "CREATE ACCOUNT";
            linkLabel1.VisitedLinkColor = Color.White;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // Form2
            // 
            BackColor = Color.Black;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1902, 1033);
            Controls.Add(linkLabel1);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            DoubleBuffered = true;
            ForeColor = Color.FromArgb(220, 206, 163);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form8 createAccountForm = new Form8();

            createAccountForm.Show();

            this.Hide();
        }
    }
}
