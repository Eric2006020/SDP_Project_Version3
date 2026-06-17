using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;

namespace SDP_V3.UI.Views
{
    public class ProductCatalogView : UserControl
    {
        private Label lblTitle;
        private ModernButton btnAddProduct;
        private DataGridView gridProducts;

        public ProductCatalogView()
        {
            InitializeCustomUI();
            LoadDummyData();
        }

        private void InitializeCustomUI()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Padding = new Padding(20);

            // 1. The Title
            lblTitle = new Label();
            lblTitle.Text = "Furniture Inventory Catalog";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(41, 53, 65);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            this.Controls.Add(lblTitle);

            // 2. Add Product Button (Different color to distinguish from Approve button)
            btnAddProduct = new ModernButton();
            btnAddProduct.Text = "+ Add New Product";
            btnAddProduct.BackColor = Color.FromArgb(0, 120, 215); // Blue action button
            btnAddProduct.BorderRadius = 15;
            btnAddProduct.Size = new Size(160, 40);
            btnAddProduct.Location = new Point(20, 70);
            this.Controls.Add(btnAddProduct);

            // 3. The Data Table
            gridProducts = new DataGridView();
            gridProducts.Location = new Point(20, 130);
            gridProducts.Size = new Size(800, 450);
            gridProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Apply the UI Theme!
            ThemeManager.ApplyModernGridTheme(gridProducts);

            this.Controls.Add(gridProducts);
        }

        private void LoadDummyData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SKU");
            dt.Columns.Add("Product Name");
            dt.Columns.Add("Base Price");
            dt.Columns.Add("Stock Level");
            dt.Columns.Add("Customizable?");

            dt.Rows.Add("BED-001", "Oak Minimalist Bed Frame", "$850.00", "12", "Yes");
            dt.Rows.Add("SOF-022", "Velvet 3-Seater Sofa", "$1,200.00", "5", "No");
            dt.Rows.Add("TBL-005", "Mahogany Dining Table", "$600.00", "0 (Out of Stock)", "Yes");
            dt.Rows.Add("CHR-018", "Ergonomic Office Chair", "$250.00", "45", "No");

            gridProducts.DataSource = dt;
            gridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}