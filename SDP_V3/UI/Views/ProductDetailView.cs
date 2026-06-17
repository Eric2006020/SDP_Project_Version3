using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class ProductDetailView : UserControl
    {
        public ProductDetailView(string productName, string price, string imageFileName)
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Padding = new Padding(40);

            // Back Button
            Button btnBack = new Button { Text = "← Back to Catalog", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.DimGray, FlatStyle = FlatStyle.Flat, AutoSize = true, Location = new Point(40, 20), Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => {
                Panel workspace = (Panel)this.Parent;
                workspace.Controls.Clear();
                StoreCatalogView catalog = new StoreCatalogView();
                catalog.Dock = DockStyle.Fill;
                workspace.Controls.Add(catalog);
            };
            this.Controls.Add(btnBack);

            // Big Product Image
            PictureBox pic = new PictureBox { Size = new Size(500, 400), Location = new Point(40, 80), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
            try { pic.Image = Image.FromFile($"Images/{imageFileName}"); } catch { pic.BackColor = Color.MistyRose; }
            this.Controls.Add(pic);

            // Details Panel (Right side)
            Label lblName = new Label { Text = productName, Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), AutoSize = true, Location = new Point(580, 80) };
            this.Controls.Add(lblName);

            Label lblPrice = new Label { Text = price, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 120, 215), AutoSize = true, Location = new Point(580, 130) };
            this.Controls.Add(lblPrice);

            Label lblDesc = new Label { Text = "Premium quality materials engineered for maximum comfort and durability. This item supports full customization via the PLF design department.", Font = new Font("Segoe UI", 12F), ForeColor = Color.DimGray, AutoSize = false, Size = new Size(400, 100), Location = new Point(580, 180) };
            this.Controls.Add(lblDesc);

            ModernButton btnAddCart = new ModernButton { Text = "Add to Cart", BackColor = Color.MediumSeaGreen, Size = new Size(250, 50), BorderRadius = 25, Location = new Point(580, 300) };
            btnAddCart.Click += (s, e) => MessageBox.Show($"{productName} added to your cart!", "Success");
            this.Controls.Add(btnAddCart);
        }
    }
}