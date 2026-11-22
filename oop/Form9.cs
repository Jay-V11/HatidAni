// ================= FILE: Form9.cs =================
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form9 : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UserRole CurrentRole { get; set; } = UserRole.Vendor;

        public Form9()
        {
            InitializeComponent();
            ApplyUsernameLabelOverlay();
        }

        public Form9(UserRole role) : this()
        {
            CurrentRole = role;
        }

        private void ApplyUsernameLabelOverlay()
        {
            UpdatePromptControl(this, "Username");

            Control parentContainer = textBox5.Parent ?? this;
            if (!parentContainer.Controls.ContainsKey("lblUsernameOverlay"))
            {
                int leftX = (button2 != null && button2.Parent == parentContainer)
                    ? button2.Left
                    : Math.Max(10, textBox5.Left - 195);

                int width = Math.Max(155, (textBox5.Left - 10) - leftX);
                int height = textBox5.Height + 10;
                int topY = textBox5.Top - 5;

                Color cardBg = SampleCardBackgroundColor(parentContainer, leftX + 4, topY - 8);

                Label lblUsername = new Label
                {
                    Name = "lblUsernameOverlay",
                    Text = "Username",
                    Font = new Font("Segoe UI", 14.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(35, 35, 35),
                    BackColor = cardBg,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Size = new Size(width, height),
                    Location = new Point(leftX, topY)
                };

                parentContainer.Controls.Add(lblUsername);
                lblUsername.BringToFront();
            }
        }

        private static Color SampleCardBackgroundColor(Control container, int sampleX, int sampleY)
        {
            try
            {
                if (container.BackgroundImage is Bitmap bmp &&
                    container.ClientSize.Width > 0 &&
                    container.ClientSize.Height > 0)
                {
                    int imgX = Math.Clamp((int)(sampleX * ((double)bmp.Width / container.ClientSize.Width)), 0, bmp.Width - 1);
                    int imgY = Math.Clamp((int)(sampleY * ((double)bmp.Height / container.ClientSize.Height)), 0, bmp.Height - 1);
                    return bmp.GetPixel(imgX, imgY);
                }
            }
            catch { }

            return Color.FromArgb(229, 232, 230);
        }

        private static void UpdatePromptControl(Control parent, string promptText)
        {
            foreach (Control c in parent.Controls)
            {
                if ((c is Label || c is LinkLabel) &&
                    c.Text.Contains("Id", StringComparison.OrdinalIgnoreCase))
                {
                    c.Text = promptText;
                }
                if (c.HasChildren)
                {
                    UpdatePromptControl(c, promptText);
                }
            }
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            ApplyUsernameLabelOverlay();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 vendorloginForm = new Form3();
            vendorloginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox5.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your Vendor Username.", "Verification Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return;
            }

            UserAccount? matchedUser = AppDatabase.FindByUsernameAndRole(username, UserRole.Vendor);
            if (matchedUser == null)
            {
                MessageBox.Show($"No Vendor account found with username '{username}'.", "Verification Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.SelectAll();
                textBox5.Focus();
                return;
            }

            string tempPassword = AppDatabase.GenerateTemporaryPassword();
            matchedUser.Password = tempPassword;
            matchedUser.MustChangePassword = true;

            MessageBox.Show(
                $"Username '{matchedUser.Username}' verified!\n\n" +
                $"Temporary Password: {tempPassword}\n\n" +
                "Please set your new password now.",
                "Temporary Password Issued",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Form20 resetForm = new Form20(matchedUser);
            resetForm.Show();
            this.Hide();
        }

        private void textBox5_TextChanged(object sender, EventArgs e) { }
    }
}