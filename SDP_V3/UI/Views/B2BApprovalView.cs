using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    // 1. Removed the 'partial' keyword here!
    public class B2BApprovalView : UserControl
    {
        private Label lblTitle;
        private ModernButton btnApprove;
        private DataGridView gridB2B;

        public B2BApprovalView()
        {
            // 2. Removed InitializeComponent();

            // We strictly use our own pure C# layout now
            InitializeCustomUI();
            LoadDummyData();
        }

        private void InitializeCustomUI()
        {
            // Set background color of the workspace
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Padding = new Padding(20);

            // 1. The Title
            lblTitle = new Label();
            lblTitle.Text = "Pending B2B Applications";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(41, 53, 65);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            this.Controls.Add(lblTitle);

            // 2. The Custom Action Button
            btnApprove = new ModernButton();
            btnApprove.Text = "Approve Selected";
            btnApprove.BackColor = Color.MediumSeaGreen;
            btnApprove.BorderRadius = 15;
            btnApprove.Size = new Size(160, 40);
            btnApprove.Location = new Point(20, 70);
            btnApprove.Click += BtnApprove_Click; // Wire up the click event
            this.Controls.Add(btnApprove);

            // 3. The Data Table
            gridB2B = new DataGridView();
            gridB2B.Location = new Point(20, 130);
            gridB2B.Size = new Size(800, 450);

            // Anchor so it stretches if the user resizes the main window
            gridB2B.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // APPLY OUR MODERN THEME MAGIC!
            ThemeManager.ApplyModernGridTheme(gridB2B);

            this.Controls.Add(gridB2B);
        }

        private void LoadDummyData()
        {
            // Build a temporary table to test our UI
            DataTable dt = new DataTable();
            dt.Columns.Add("User ID");
            dt.Columns.Add("Company Name");
            dt.Columns.Add("Contact Email");
            dt.Columns.Add("Date Applied");
            dt.Columns.Add("Status");

            // Add some test rows
            dt.Rows.Add("1042", "Legend Motor Co.", "purchasing@legendmotor.com", "2026-06-15", "Pending Review");
            dt.Rows.Add("1045", "Global Furnishings", "admin@globalfurnish.com", "2026-06-16", "Pending Review");
            dt.Rows.Add("1050", "HK Estates", "procurement@hkestates.hk", "2026-06-17", "Pending Review");

            gridB2B.DataSource = dt;

            // Make columns stretch to fill the grid width
            gridB2B.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (gridB2B.SelectedRows.Count > 0)
            {
                // Grab the company name from the selected row
                string company = gridB2B.SelectedRows[0].Cells["Company Name"].Value.ToString();

                MessageBox.Show($"Successfully approved B2B status for: {company}!",
                                "Approval Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please click on a row to select a company first.",
                                "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}