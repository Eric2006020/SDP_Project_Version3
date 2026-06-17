using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class PublicHomeView : UserControl
    {
        public PublicHomeView()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.AutoScroll = true; // Enables scrolling if the user makes the window smaller
            this.Padding = new Padding(0, 0, 0, 50);

            // --- 1. HERO BANNER SECTION (Top of the page) ---
            Panel pnlHero = new Panel();
            pnlHero.Dock = DockStyle.Top; // Locks to the top and stretches full width
            pnlHero.Height = 280;
            pnlHero.BackColor = Color.FromArgb(41, 53, 65); // Elegant dark navy background

            Label lblWelcome = new Label();
            lblWelcome.Text = "Modern Furniture for Modern Living.";
            lblWelcome.Font = new Font("Segoe UI", 28F, FontStyle.Bold); // Calibrated Header Font
            lblWelcome.ForeColor = Color.White;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(50, 60);

            Label lblSubtext = new Label();
            lblSubtext.Text = "Discover premium quality collections designed to elevate your home.\nRegister for a B2B account today for exclusive corporate pricing.";
            lblSubtext.Font = new Font("Segoe UI", 12F, FontStyle.Regular); // Calibrated Body Font
            lblSubtext.ForeColor = Color.LightGray;
            lblSubtext.AutoSize = true;
            lblSubtext.Location = new Point(55, 130);

            ModernButton btnShopNow = new ModernButton();
            btnShopNow.Text = "Shop the Catalog";
            btnShopNow.BackColor = Color.FromArgb(0, 120, 215);
            btnShopNow.ForeColor = Color.White;
            btnShopNow.Size = new Size(200, 45);
            btnShopNow.BorderRadius = 22;
            btnShopNow.Location = new Point(55, 195);
            btnShopNow.Click += (s, e) => {
                // Navigate directly to the Store Catalog when clicked!
                Panel workspace = (Panel)this.Parent;
                if (workspace != null)
                {
                    workspace.Controls.Clear();
                    StoreCatalogView catalog = new StoreCatalogView();
                    catalog.Dock = DockStyle.Fill;
                    workspace.Controls.Add(catalog);
                }
            };

            pnlHero.Controls.Add(lblWelcome);
            pnlHero.Controls.Add(lblSubtext);
            pnlHero.Controls.Add(btnShopNow);
            this.Controls.Add(pnlHero);


            // --- 2. FEATURED PRODUCTS SECTION (Bottom of the page) ---
            Label lblFeatured = new Label();
            lblFeatured.Text = "Featured Collections";
            lblFeatured.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblFeatured.ForeColor = Color.FromArgb(41, 53, 65);
            lblFeatured.AutoSize = true;
            lblFeatured.Location = new Point(50, 310);
            this.Controls.Add(lblFeatured);

            // Flow layout dynamically wraps the cards if the window resizes
            FlowLayoutPanel flpFeatured = new FlowLayoutPanel();
            flpFeatured.Location = new Point(50, 360);
            flpFeatured.Size = new Size(1100, 380);
            flpFeatured.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpFeatured.AutoScroll = false;
            flpFeatured.WrapContents = true;

            // Load some of the new photos you uploaded!
            flpFeatured.Controls.Add(CreateFeaturedCard("Queen Bed Frame", "Beds", "$850.00", "queen-bed-frame.jpg"));
            flpFeatured.Controls.Add(CreateFeaturedCard("Velvet 3-Seater Sofa", "Sofas", "$1,200.00", "fabric-sofa.jpg"));
            flpFeatured.Controls.Add(CreateFeaturedCard("Wooden Wardrobe", "Storage", "$900.00", "wooden-wardrobe.jpg"));

            this.Controls.Add(flpFeatured);
        }

        // Reuses our awesome Card Generator logic so the homepage looks just like the shop!
        private Panel CreateFeaturedCard(string name, string category, string price, string imageFileName)
        {
            Panel card = new Panel { Size = new Size(240, 340), BackColor = Color.White, Margin = new Padding(0, 0, 30, 30), Cursor = Cursors.Hand };
            card.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid); };

            PictureBox pic = new PictureBox { Size = new Size(240, 200), Location = new Point(0, 0), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
            try { pic.Image = Image.FromFile($"Images/{imageFileName}"); } catch { pic.BackColor = Color.MistyRose; }
            card.Controls.Add(pic);

            Label lblName = new Label { Text = name, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), Location = new Point(10, 210), AutoSize = false, Size = new Size(220, 45) };
            card.Controls.Add(lblName);

            Label lblCat = new Label { Text = category, Font = new Font("Segoe UI", 9F), ForeColor = Color.DimGray, Location = new Point(10, 260), AutoSize = true };
            card.Controls.Add(lblCat);

            Label lblPrice = new Label { Text = price, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 120, 215), Location = new Point(10, 290), AutoSize = true };
            card.Controls.Add(lblPrice);

            // Clicking a featured product takes them straight to the detail page
            EventHandler openDetails = (s, e) => {
                Panel workspace = (Panel)this.Parent;
                if (workspace != null)
                {
                    workspace.Controls.Clear();
                    ProductDetailView detailView = new ProductDetailView(name, price, imageFileName);
                    detailView.Dock = DockStyle.Fill;
                    workspace.Controls.Add(detailView);
                }
            };

            card.Click += openDetails;
            pic.Click += openDetails;
            lblName.Click += openDetails;
            lblPrice.Click += openDetails;

            return card;
        }
    }
}