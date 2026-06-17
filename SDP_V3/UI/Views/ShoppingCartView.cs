using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class ShoppingCartView : UserControl
    {
        private DataGridView gridCart;
        private Panel pnlSummary;

        public ShoppingCartView()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Padding = new Padding(30);

            // --- 1. Page Title ---
            Label lblTitle = new Label { Text = "Your Shopping Cart", Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), AutoSize = true, Location = new Point(30, 20) };
            this.Controls.Add(lblTitle);

            // --- 2. NULL/EMPTY SAFETY CHECK ---
            // For now, we manually set this to true to see the Empty UI. 
            // Later, we will check: if (SessionManager.CartItems.Count == 0)
            bool isCartEmpty = true;

            if (isCartEmpty)
            {
                RenderEmptyCart();
            }
            else
            {
                RenderFullCart();
            }
        }

        private void RenderEmptyCart()
        {
            // Center a friendly message and a button on the screen
            Label lblEmpty = new Label();
            lblEmpty.Text = "Your cart is currently empty 🛒";
            lblEmpty.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblEmpty.ForeColor = Color.Silver;
            lblEmpty.AutoSize = true;
            lblEmpty.Location = new Point(400, 250);
            this.Controls.Add(lblEmpty);

            ModernButton btnShop = new ModernButton();
            btnShop.Text = "Continue Shopping";
            btnShop.BackColor = Color.FromArgb(0, 120, 215);
            btnShop.Size = new Size(200, 45);
            btnShop.BorderRadius = 20;
            btnShop.Location = new Point(480, 320);
            btnShop.Click += (s, e) => {
                // Navigate back to the Catalog safely!
                Panel workspace = (Panel)this.Parent;
                if (workspace != null)
                {
                    workspace.Controls.Clear();
                    StoreCatalogView catalog = new StoreCatalogView();
                    catalog.Dock = DockStyle.Fill;
                    workspace.Controls.Add(catalog);
                }
            };
            this.Controls.Add(btnShop);
        }

        private void RenderFullCart()
        {
            // --- Left Side: Cart Items Table ---
            gridCart = new DataGridView { Location = new Point(30, 80), Size = new Size(700, 400), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left };
            ThemeManager.ApplyModernGridTheme(gridCart);
            LoadDummyCartData(); // Safely load data now
            this.Controls.Add(gridCart);

            // --- Right Side: Order Summary Panel ---
            pnlSummary = new Panel { Size = new Size(300, 300), Location = new Point(760, 80), BackColor = Color.White, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            pnlSummary.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, pnlSummary.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid); };

            Label lblSummaryTitle = new Label { Text = "Order Summary", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            Label lblSubtotal = new Label { Text = "Subtotal:  $1,450.00", Font = new Font("Segoe UI", 11F), ForeColor = Color.DimGray, Location = new Point(20, 70), AutoSize = true };
            Label lblTax = new Label { Text = "Taxes (0%):  $0.00", Font = new Font("Segoe UI", 11F), ForeColor = Color.DimGray, Location = new Point(20, 110), AutoSize = true };
            Panel divider = new Panel { Size = new Size(260, 1), Location = new Point(20, 150), BackColor = Color.LightGray };
            Label lblTotal = new Label { Text = "Total: $1,450.00", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), Location = new Point(20, 170), AutoSize = true };

            ModernButton btnCheckout = new ModernButton { Text = "Proceed to Checkout", BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Size = new Size(260, 45), BorderRadius = 20, Location = new Point(20, 230) };
            btnCheckout.Click += (s, e) => MessageBox.Show("Checkout process initiating...", "Checkout");

            pnlSummary.Controls.Add(lblSummaryTitle);
            pnlSummary.Controls.Add(lblSubtotal);
            pnlSummary.Controls.Add(lblTax);
            pnlSummary.Controls.Add(divider);
            pnlSummary.Controls.Add(lblTotal);
            pnlSummary.Controls.Add(btnCheckout);

            this.Controls.Add(pnlSummary);
        }

        private void LoadDummyCartData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Product");
            dt.Columns.Add("Unit Price");
            dt.Columns.Add("Qty");
            dt.Columns.Add("Total");

            dt.Rows.Add("Oak Minimalist Bed Frame", "$850.00", "1", "$850.00");
            dt.Rows.Add("Mahogany Dining Table", "$600.00", "1", "$600.00");

            gridCart.DataSource = dt;
            gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCart.Columns["Qty"].FillWeight = 30;
        }
    }
}