using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;
using SDP_V3.UI.Views;
using SDP_V3.BLL.State;

namespace SDP_V3.UI.Forms
{
    public class MainFrame : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlWorkspace;

        public MainFrame()
        {
            this.Text = "Premium Living Furniture";
            this.Size = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1024, 768);
            this.BackColor = Color.FromArgb(245, 246, 250);

            pnlWorkspace = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 246, 250) };
            this.Controls.Add(pnlWorkspace);

            SessionManager.OnLoginStateChanged += (s, e) => BuildDynamicLayout();

            BuildDynamicLayout();
        }

        private void BuildDynamicLayout()
        {
            if (pnlHeader != null) this.Controls.Remove(pnlHeader);
            if (pnlSidebar != null) this.Controls.Remove(pnlSidebar);

            if (SessionManager.IsLoggedIn && SessionManager.CurrentUser.Role != "Customer")
            {
                BuildStaffDashboard();
                // Force load staff dashboard if coming from public/login
                if (pnlWorkspace.Controls.Count == 0 || pnlWorkspace.Controls[0] is PublicHomeView || pnlWorkspace.Controls[0] is LoginView)
                    LoadScreen(new B2BApprovalView());
            }
            else
            {
                BuildCustomerStorefront();
                // Only load Home if the workspace is completely empty (preserves the screen if they just logged in to see cart!)
                if (pnlWorkspace.Controls.Count == 0)
                    LoadScreen(new PublicHomeView());
            }

            pnlWorkspace.BringToFront();
        }

        // --- LAYOUT A: CUSTOMER STOREFRONT ---
        private void BuildCustomerStorefront()
        {
            pnlHeader = new Panel { Height = 80, Dock = DockStyle.Top, BackColor = Color.White };
            pnlHeader.Controls.Add(new Panel { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.LightGray });

            Label lblLogo = new Label { Text = "🛋️ PLF Store", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), AutoSize = false, Size = new Size(180, 40), Location = new Point(30, 25) };
            pnlHeader.Controls.Add(lblLogo);

            // Left Navigation Links
            FlowLayoutPanel navPanel = new FlowLayoutPanel { Location = new Point(230, 20), Size = new Size(600, 50), WrapContents = false };

            Button btnHome = CreateFlatButton("Home"); btnHome.Click += (s, e) => LoadScreen(new PublicHomeView());
            Button btnShop = CreateFlatButton("Shop"); btnShop.Click += (s, e) => LoadScreen(new StoreCatalogView());
            Button btnSupport = CreateFlatButton("Support"); btnSupport.Click += (s, e) => CheckLoginAndLoad(new SupportMailboxView());
            Button btnCart = CreateFlatButton("🛒 Cart (0)"); btnCart.Click += (s, e) => CheckLoginAndLoad(new ShoppingCartView());

            navPanel.Controls.AddRange(new Control[] { btnHome, btnShop, btnSupport, btnCart });

            // Right-Docked Panel ensures Login Button never gets lost off-screen!
            Panel pnlRightSide = new Panel { Dock = DockStyle.Right, Width = 300, BackColor = Color.White };

            if (SessionManager.IsLoggedIn)
            {
                Button btnAccount = CreateFlatButton("My Account");
                btnAccount.Click += (s, e) => LoadScreen(new AccountDashboardView());
                navPanel.Controls.Add(btnAccount);

                ModernButton btnLogout = new ModernButton { Text = "Logout", BackColor = Color.IndianRed, Size = new Size(100, 40), BorderRadius = 20, Location = new Point(170, 20) };
                btnLogout.Click += (s, e) => { SessionManager.Logout(); LoadScreen(new PublicHomeView()); };
                pnlRightSide.Controls.Add(btnLogout);
            }
            else
            {
                ModernButton btnLogin = new ModernButton { Text = "Login / Register", BackColor = Color.FromArgb(0, 120, 215), Size = new Size(150, 40), BorderRadius = 20, Location = new Point(120, 20) };
                btnLogin.Click += (s, e) => LoadScreen(new LoginView(this));
                pnlRightSide.Controls.Add(btnLogin);
            }

            pnlHeader.Controls.Add(navPanel);
            pnlHeader.Controls.Add(pnlRightSide);
            this.Controls.Add(pnlHeader);
        }

        // --- LAYOUT B: STAFF DASHBOARD ---
        private void BuildStaffDashboard()
        {
            pnlSidebar = new Panel { Width = 250, Dock = DockStyle.Left, BackColor = Color.FromArgb(41, 53, 65) };

            Label lblLogo = new Label { Text = "PLF Admin", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(60, 25) };
            Panel pnlLogo = new Panel { Height = 80, Dock = DockStyle.Top, BackColor = Color.FromArgb(31, 43, 55) };
            pnlLogo.Controls.Add(lblLogo);

            ModernButton btnLogout = CreateSidebarButton("Logout", Color.IndianRed);
            btnLogout.Click += (s, e) => { SessionManager.Logout(); LoadScreen(new PublicHomeView()); };

            ModernButton btnCatalog = CreateSidebarButton("Product Catalog", Color.FromArgb(41, 53, 65));
            btnCatalog.Click += (s, e) => LoadScreen(new StoreCatalogView());

            ModernButton btnDashboard = CreateSidebarButton("B2B Dashboard", Color.FromArgb(41, 53, 65));
            btnDashboard.Click += (s, e) => LoadScreen(new B2BApprovalView());

            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnCatalog);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(pnlLogo);

            this.Controls.Add(pnlSidebar);
        }

        // --- HELPER METHODS ---
        private Button CreateFlatButton(string text)
        {
            return new Button { Text = text, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.DimGray, FlatStyle = FlatStyle.Flat, AutoSize = true, Cursor = Cursors.Hand, Padding = new Padding(10, 5, 10, 5), Margin = new Padding(5, 0, 5, 0) };
        }

        private ModernButton CreateSidebarButton(string text, Color color)
        {
            return new ModernButton { Text = text, BorderRadius = 0, Height = 50, Dock = DockStyle.Top, BackColor = color, TextAlign = ContentAlignment.MiddleCenter };
        }

        public void LoadScreen(UserControl screen)
        {
            pnlWorkspace.Controls.Clear();
            screen.Dock = DockStyle.Fill;
            pnlWorkspace.Controls.Add(screen);
        }

        // --- THE INTERRUPT & RESUME ROUTER ---
        private void CheckLoginAndLoad(UserControl targetScreen)
        {
            if (SessionManager.IsLoggedIn)
            {
                LoadScreen(targetScreen);
            }
            else
            {
                // Pass the requested screen INTO the Login View so it remembers it!
                LoadScreen(new LoginView(this, targetScreen));
            }
        }
    }
}