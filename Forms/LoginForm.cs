using System;
using System.Drawing;
using System.Windows.Forms;

namespace tagUMpay
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblMessage;
        private Panel loginCard;

#pragma warning disable CS8618
        public LoginForm()
#pragma warning restore CS8618
        {
            SetupUI();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Login";
            MinimumSize = new Size(760, 560);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = AppTheme.BlushCanvas;

            Panel headerPanel = AppTheme.CreateTopBanner(
                "Employee Payroll & Attendance Management"
            );

            loginCard = AppTheme.CreateRoundedCard(16);
            loginCard.Size = new Size(440, 390);

            // Top accent strip inside the login card
            Control cardLogo = AppTheme.CreateLogoControl(22f);
            // Draw maroon badge behind the card logo
            Panel badgeBox = new Panel
            {
                Size = new Size(cardLogo.Width + 24, cardLogo.Height + 10),
                Location = new Point((loginCard.Width - (cardLogo.Width + 24)) / 2, 26),
                BackColor = AppTheme.MidnightBurgundy
            };
            cardLogo.Location = new Point(12, 5);
            badgeBox.Controls.Add(cardLogo);

            Label lblCardTitle = new Label
            {
                Text = "Sign In to Your Account",
                Font = AppTheme.HeadingFont(15f),
                ForeColor = AppTheme.MidnightBurgundy,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(360, 32),
                Location = new Point(40, 78),
                BackColor = Color.Transparent
            };

            Label lblCardSub = new Label
            {
                Text = "Enter your institutional credentials to continue",
                Font = AppTheme.LabelFont(9f),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(360, 20),
                Location = new Point(40, 110),
                BackColor = Color.Transparent
            };

            Label lblUser = new Label
            {
                Text = "USERNAME",
                Font = AppTheme.LabelFont(8.5f, bold: true),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(40, 146),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            txtUsername = AppTheme.CreateRoundedInputBox(
                loginCard,
                new Point(40, 168),
                360,
                isPassword: false
            );

            Label lblPass = new Label
            {
                Text = "PASSWORD",
                Font = AppTheme.LabelFont(8.5f, bold: true),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(40, 218),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            txtPassword = AppTheme.CreateRoundedInputBox(
                loginCard,
                new Point(40, 240),
                360,
                isPassword: true
            );

            lblMessage = new Label
            {
                ForeColor = Color.Firebrick,
                Font = AppTheme.LabelFont(8.5f, bold: true),
                Location = new Point(40, 286),
                Size = new Size(360, 22),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            btnLogin = new Button
            {
                Text = "LOG IN",
                Location = new Point(40, 316),
                Size = new Size(360, 42)
            };
            AppTheme.StylePrimaryButton(btnLogin);
            btnLogin.Click += BtnLogin_Click;

            loginCard.Controls.Add(badgeBox);
            loginCard.Controls.Add(lblCardTitle);
            loginCard.Controls.Add(lblCardSub);
            loginCard.Controls.Add(lblUser);
            loginCard.Controls.Add(lblPass);
            loginCard.Controls.Add(lblMessage);
            loginCard.Controls.Add(btnLogin);

            Controls.Add(loginCard);
            Controls.Add(headerPanel);

            AcceptButton = btnLogin;

            Resize += (s, e) => CenterLoginCard(headerPanel);
            Shown += (s, e) => CenterLoginCard(headerPanel);
        }

        private void CenterLoginCard(Panel headerPanel)
        {
            int availableHeight = ClientSize.Height - headerPanel.Height;
            int x = Math.Max(20, (ClientSize.Width - loginCard.Width) / 2);
            int y = headerPanel.Height + Math.Max(20, (availableHeight - loginCard.Height) / 2);
            loginCard.Location = new Point(x, y);
        }

        private User? FindAccount(string username)
        {
            Admin admin = DatabaseHelper.GetAdminByUsername(username);
            if (admin != null)
            {
                return admin;
            }

            Employee employee = EmployeeManager.GetEmployeeByUsername(username);
            if (employee != null)
            {
                return employee;
            }

            return null;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblMessage.Text = "";

            try
            {
                User? currentUser = FindAccount(txtUsername.Text.Trim());

                if (currentUser == null)
                {
                    lblMessage.Text = "Invalid username or password.";
                    return;
                }

                currentUser.SetEnteredPassword(txtPassword.Text);

                if (!currentUser.authenticate())
                {
                    lblMessage.Text = "Invalid username or password.";
                    return;
                }

                txtPassword.Clear();
                Hide();
                currentUser.getDashboardOptions();
                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection error: " + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}