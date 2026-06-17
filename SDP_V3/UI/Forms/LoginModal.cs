using System;
using System.Drawing;
using System.Windows.Forms;
using SDP_V3.UI.Components;
using SDP_V3.UI.Forms;
using SDP_V3.DAL.Repositories;
using SDP_V3.BLL.State;

namespace SDP_V3.UI.Views
{
    public class LoginModel : UserControl
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Panel pnlCard;

        private MainFrame _parentFrame;
        private UserControl _nextScreen;

        public LoginModel(MainFrame parent, UserControl nextScreen = null)
        {
            _parentFrame = parent;
            _nextScreen = nextScreen;

            this.BackColor = Color.FromArgb(245, 246, 250);

            pnlCard = new Panel { Size = new Size(400, 500), BackColor = Color.White };
            pnlCard.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, pnlCard.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid); };

            Label lblTitle = new Label { Text = "System Login", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 53, 65), AutoSize = true, Location = new Point(100, 40) };
            Label lblEmail = new Label { Text = "Email Address", Font = new Font("Segoe UI", 10F), AutoSize = true, Location = new Point(50, 120) };
            txtEmail = new TextBox { Location = new Point(50, 150), Size = new Size(280, 30), Font = new Font("Segoe UI", 12F) };

            Label lblPassword = new Label { Text = "Password", Font = new Font("Segoe UI", 10F), AutoSize = true, Location = new Point(50, 200) };
            txtPassword = new TextBox { Location = new Point(50, 230), Size = new Size(280, 30), Font = new Font("Segoe UI", 12F), PasswordChar = '●' };

            ModernButton btnLogin = new ModernButton { Text = "Login", BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Location = new Point(50, 300), Size = new Size(280, 45), BorderRadius = 20 };
            btnLogin.Click += BtnLogin_Click;

            // Developer Testing Buttons
            Button btnBypassCustomer = new Button { Text = "Test as Customer", Location = new Point(50, 380), Size = new Size(130, 30), FlatStyle = FlatStyle.Flat };
            btnBypassCustomer.FlatAppearance.BorderSize = 0;
            btnBypassCustomer.Click += (s, e) => ForceTestLogin("Customer");

            Button btnBypassStaff = new Button { Text = "Test as Staff", Location = new Point(200, 380), Size = new Size(130, 30), FlatStyle = FlatStyle.Flat };
            btnBypassStaff.FlatAppearance.BorderSize = 0;
            btnBypassStaff.Click += (s, e) => ForceTestLogin("IT Admin");

            pnlCard.Controls.AddRange(new Control[] { lblTitle, lblEmail, txtEmail, lblPassword, txtPassword, btnLogin, btnBypassCustomer, btnBypassStaff });
            this.Controls.Add(pnlCard);

            this.Resize += (s, e) => { pnlCard.Left = (this.Width - pnlCard.Width) / 2; pnlCard.Top = (this.Height - pnlCard.Height) / 2; };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var user = UserRepository.AuthenticateUser(txtEmail.Text, txtPassword.Text);
                if (user != null) { CompleteLogin(user); }
                else { MessageBox.Show("Invalid Email or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            catch (Exception ex) { MessageBox.Show("Database Connection Error.\n" + ex.Message, "Error"); }
        }

        private void ForceTestLogin(string role)
        {
            var testUser = new Models.Entities.User { FirstName = "Test", LastName = role == "Customer" ? "User" : "Admin", Role = role };
            CompleteLogin(testUser);
        }

        private void CompleteLogin(Models.Entities.User user)
        {
            SessionManager.Login(user);

            if (_nextScreen != null && user.Role == "Customer")
            {
                _parentFrame.LoadScreen(_nextScreen);
            }
            else if (user.Role == "Customer")
            {
                _parentFrame.LoadScreen(new PublicHomeView());
            }
            else
            {
                _parentFrame.LoadScreen(new B2BApprovalView());
            }
        }

    }
}