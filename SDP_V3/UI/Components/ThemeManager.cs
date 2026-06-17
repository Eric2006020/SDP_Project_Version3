using System;
using System.Drawing;
using System.Windows.Forms;

namespace SDP_V3.UI.Components
{
    public static class ThemeManager
    {
        /// <summary>
        /// Applies a modern, flat SaaS-style theme to any DataGridView.
        /// </summary>
        public static void ApplyModernGridTheme(DataGridView grid)
        {
            // 1. Basic Setup & Borders
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(230, 230, 230); // Very light gray divider lines

            // 2. Remove the default chunky left-side row selector
            grid.RowHeadersVisible = false;

            // 3. Selection mode (select whole row, not just one cell)
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false; // We will use custom forms to add data
            grid.AllowUserToResizeRows = false;

            // 4. Header Styling (Must disable visual styles first!)
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = Color.FromArgb(41, 53, 65); // Dark Slate/Navy Blue
            headerStyle.ForeColor = Color.White;
            headerStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.Padding = new Padding(10, 0, 0, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(41, 53, 65);
            headerStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle = headerStyle;

            // 5. Row Styling
            grid.RowTemplate.Height = 45; // Give the data room to breathe

            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            rowStyle.BackColor = Color.White;
            rowStyle.ForeColor = Color.FromArgb(64, 64, 64); // Dark gray text, not pure black
            rowStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            rowStyle.SelectionBackColor = Color.FromArgb(228, 235, 246); // Soft pale blue highlight
            rowStyle.SelectionForeColor = Color.FromArgb(41, 53, 65); // Keep text dark on selection
            rowStyle.Padding = new Padding(10, 0, 0, 0);
            grid.DefaultCellStyle = rowStyle;

            // 6. Optional: Alternating row colors for better readability
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            altRowStyle.BackColor = Color.FromArgb(250, 250, 250); // Very subtle off-white
            grid.AlternatingRowsDefaultCellStyle = altRowStyle;
        }
    }
}