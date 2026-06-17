using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class StoreCatalogView : UserControl
    {
        private Panel pnlFilters;
        private Panel pnlProducts;
        private FlowLayoutPanel flpGallery; // This replaces the GridView!

        public StoreCatalogView()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);

            // --- 1. Left Hand Filter Sidebar (Same as before) ---
            pnlFilters = new Panel();
            pnlFilters.Width = 250;
            pnlFilters.Dock = DockStyle.Left;
            pnlFilters.BackColor = Color.White;

            Panel filterBorder = new Panel { Width = 1, Dock = DockStyle.Right, BackColor = Color.LightGray };
            pnlFilters.Controls.Add(filterBorder);

            Label lblFilterTitle = new Label { Text = "Filters", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            pnlFilters.Controls.Add(lblFilterTitle);

            Label lblCategory = new Label { Text = "Category", Font = new Font("Segoe UI", 10F), AutoSize = true, Location = new Point(20, 70) };
            ComboBox cmbCategory = new ComboBox { Location = new Point(20, 95), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cmbCategory.Items.AddRange(new string[] { "All Products", "Beds & Mattresses", "Sofas & Chairs", "Tables & Desks" });
            cmbCategory.SelectedIndex = 0;
            pnlFilters.Controls.Add(lblCategory);
            pnlFilters.Controls.Add(cmbCategory);

            Label lblPrice = new Label { Text = "Price Range", Font = new Font("Segoe UI", 10F), AutoSize = true, Location = new Point(20, 150) };
            ComboBox cmbPrice = new ComboBox { Location = new Point(20, 175), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cmbPrice.Items.AddRange(new string[] { "Any Price", "Under $500", "$500 - $1,000", "Over $1,000" });
            cmbPrice.SelectedIndex = 0;
            pnlFilters.Controls.Add(lblPrice);
            pnlFilters.Controls.Add(cmbPrice);

            ModernButton btnApplyFilters = new ModernButton { Text = "Apply Filters", BackColor = Color.FromArgb(41, 53, 65), Size = new Size(200, 40), Location = new Point(20, 240), BorderRadius = 10 };
            pnlFilters.Controls.Add(btnApplyFilters);


            // --- 2. Main Product Display Area ---
            pnlProducts = new Panel();
            pnlProducts.Dock = DockStyle.Fill;

            // Title padding
            Label lblCatalogTitle = new Label { Text = "All Furniture", Font = new Font("Segoe UI", 18F, FontStyle.Bold), AutoSize = true, Location = new Point(30, 20) };
            pnlProducts.Controls.Add(lblCatalogTitle);

            // FlowLayoutPanel dynamically wraps elements like a flexbox in web design!
            flpGallery = new FlowLayoutPanel();
            flpGallery.Location = new Point(30, 70);
            flpGallery.Size = new Size(800, 600);
            flpGallery.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpGallery.AutoScroll = true; // Adds a scrollbar if we have too many products
            pnlProducts.Controls.Add(flpGallery);

            LoadProductCards();

            // Assemble
            this.Controls.Add(pnlProducts);
            this.Controls.Add(pnlFilters);
            pnlProducts.BringToFront();
        }

        private void LoadProductCards()
        {
            // We pass the exact filename of the images you uploaded
            flpGallery.Controls.Add(CreateProductCard("Velvet 3-Seater Sofa", "Sofas & Chairs", "$1,200.00", "fabric-sofa.jpg"));
            flpGallery.Controls.Add(CreateProductCard("Industrial Bookshelf", "Storage", "$450.00", "industrial-bookshelf.jpg"));
            flpGallery.Controls.Add(CreateProductCard("Large Dining Table", "Tables & Desks", "$600.00", "large-dining-table.jpg"));
            flpGallery.Controls.Add(CreateProductCard("Oak Dining Chair", "Sofas & Chairs", "$120.00", "oak-dining-chair.jpg"));
        }

        // --- THE MAGIC CARD GENERATOR ---
        private Panel CreateProductCard(string name, string category, string price, string imageFileName)
        {
            Panel card = new Panel { Size = new Size(240, 340), BackColor = Color.White, Margin = new Padding(15), Cursor = Cursors.Hand };
            card.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid); };

            // 1. Load the Real Photo
            PictureBox pic = new PictureBox();
            pic.Size = new Size(240, 200);
            pic.Location = new Point(0, 0);
            pic.SizeMode = PictureBoxSizeMode.Zoom; // This makes the photo fit the box perfectly!
            pic.BackColor = Color.White;

            try
            {
                // Attempt to load the image from the Images folder
                pic.Image = Image.FromFile($"Images/{imageFileName}");
            }
            catch
            {
                // If it fails (e.g. you forgot to set "Copy if newer"), show a red error block
                pic.BackColor = Color.MistyRose;
            }
            card.Controls.Add(pic);

            // 2. Product Details
            Label lblName = new Label { Text = name, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), Location = new Point(10, 210), AutoSize = false, Size = new Size(220, 45) };
            card.Controls.Add(lblName);

            Label lblCat = new Label { Text = category, Font = new Font("Segoe UI", 9F), ForeColor = Color.DimGray, Location = new Point(10, 260), AutoSize = true };
            card.Controls.Add(lblCat);

            Label lblPrice = new Label { Text = price, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 120, 215), Location = new Point(10, 290), AutoSize = true };
            card.Controls.Add(lblPrice);

            // 3. Click Event -> Load the Product Detail View!
            EventHandler openDetails = (s, e) => {
                // Find the main workspace and swap the screen
                Panel workspace = (Panel)this.Parent;
                workspace.Controls.Clear();
                ProductDetailView detailView = new ProductDetailView(name, price, imageFileName);
                detailView.Dock = DockStyle.Fill;
                workspace.Controls.Add(detailView);
            };

            card.Click += openDetails;
            pic.Click += openDetails;
            lblName.Click += openDetails;
            lblPrice.Click += openDetails;

            return card;
        }
    }
}