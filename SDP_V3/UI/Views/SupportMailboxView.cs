using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class SupportMailboxView : UserControl
    {
        public SupportMailboxView()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Padding = new Padding(30);

            Label lblTitle = new Label { Text = "Customer Support Mailbox", Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), AutoSize = true, Location = new Point(30, 20) };
            this.Controls.Add(lblTitle);

            ModernButton btnNewTicket = new ModernButton { Text = "+ Compose New Message", BackColor = Color.FromArgb(0, 120, 215), Size = new Size(240, 45), Location = new Point(30, 80), BorderRadius = 15 };
            this.Controls.Add(btnNewTicket);

            // Ticket Grid
            DataGridView gridTickets = new DataGridView { Location = new Point(30, 140), Size = new Size(800, 400), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            ThemeManager.ApplyModernGridTheme(gridTickets);
            this.Controls.Add(gridTickets);
        }
    }
}