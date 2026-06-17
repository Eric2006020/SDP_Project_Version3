using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class AccountDashboardView : UserControl
    {
        public AccountDashboardView()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Padding = new Padding(30);

            // Page Title
            Label lblTitle = new Label { Text = "My Account Dashboard", Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), AutoSize = true, Location = new Point(30, 20) };
            this.Controls.Add(lblTitle);

            // --- Profile Box ---
            Panel pnlProfile = new Panel { Size = new Size(350, 180), Location = new Point(30, 80), BackColor = Color.White };
            pnlProfile.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, pnlProfile.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid); };

            Label lblName = new Label { Text = "Welcome back, John Doe", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            Label lblEmail = new Label { Text = "john.doe@email.com\nTier: Standard B2C Customer", Font = new Font("Segoe UI", 11F), ForeColor = Color.DimGray, Location = new Point(20, 60), AutoSize = true };

            ModernButton btnApplyB2B = new ModernButton { Text = "Apply for B2B Corporate Status", BackColor = Color.MediumSeaGreen, Size = new Size(300, 40), Location = new Point(20, 120), BorderRadius = 10 };
            btnApplyB2B.Click += (s, e) => MessageBox.Show("B2B Application submitted! Status is now 'Pending'. Staff will review this shortly.", "Application Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);

            pnlProfile.Controls.Add(lblName);
            pnlProfile.Controls.Add(lblEmail);
            pnlProfile.Controls.Add(btnApplyB2B);
            this.Controls.Add(pnlProfile);

            // --- Order Tracking Box ---
            Panel pnlOrders = new Panel { Size = new Size(700, 300), Location = new Point(30, 290), BackColor = Color.White };
            pnlOrders.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, pnlOrders.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid); };

            Label lblOrdersTitle = new Label { Text = "Recent Orders & Tracking", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            pnlOrders.Controls.Add(lblOrdersTitle);

            // Placeholder for the order grid
            DataGridView gridOrders = new DataGridView { Location = new Point(20, 60), Size = new Size(660, 220) };
            ThemeManager.ApplyModernGridTheme(gridOrders);
            pnlOrders.Controls.Add(gridOrders);

            this.Controls.Add(pnlOrders);
        }
    }
}