using System;
using System.Drawing;
using System.Windows.Forms;

namespace tagUMpay
{
    public class EmployeeDashboardForm : Form
    {
        private readonly Employee currentEmployee;
        private Panel topBanner;
        private Panel mainContainer;

#pragma warning disable CS8618
        public EmployeeDashboardForm(Employee employee)
#pragma warning restore CS8618
        {
            currentEmployee = employee;
            SetupUI();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Employee Self-Service Portal";
            MinimumSize = new Size(860, 560);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = AppTheme.BlushCanvas;

            topBanner = AppTheme.CreateTopBanner(
                "Employee Self-Service Portal",
                portalBadgeText: "EMPLOYEE PORTAL  |  " + currentEmployee.FullName.ToUpperInvariant(),
                onLogout: () => Close()
            );

            mainContainer = new Panel
            {
                Size = new Size(760, 460),
                BackColor = Color.Transparent
            };

            // Profile Card (16px radius)
            Panel profileCard = AppTheme.CreateRoundedCard(16);
            profileCard.Location = new Point(0, 0);
            profileCard.Size = new Size(760, 235);

            Label lblProfileHeading = new Label
            {
                Text = "Personal Employment Details",
                Font = AppTheme.HeadingFont(15f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(28, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            string positionDisplay = "Position #" + currentEmployee.PositionId;
            string rateDisplay = "";
            try
            {
                Position? position = PositionManager.GetPositionById(currentEmployee.PositionId);
                if (position != null)
                {
                    positionDisplay = position.PositionName;
                    rateDisplay = "  (₱" + position.DailyRate.ToString("N2") + "/day)";
                }
            }
            catch
            {
                // Fallback to Position #ID if database lookup fails
            }

            AddProfileField(profileCard, "EMPLOYEE ID", "#" + currentEmployee.EmployeeId, 28, 68);
            AddProfileField(profileCard, "FULL NAME", currentEmployee.FullName, 260, 68);
            AddProfileField(profileCard, "EMPLOYMENT STATUS", currentEmployee.EmploymentStatus, 530, 68);

            AddProfileField(profileCard, "ASSIGNED POSITION", positionDisplay + rateDisplay, 28, 142);
            AddProfileField(profileCard, "CONTACT INFORMATION", currentEmployee.ContactInfo, 420, 142);

            profileCard.Controls.Add(lblProfileHeading);

            // Self-Service Action Cards (16px radius)
            Panel attendanceCard = AppTheme.CreateRoundedCard(16);
            attendanceCard.Location = new Point(0, 258);
            attendanceCard.Size = new Size(368, 195);

            Label lblAttTitle = new Label
            {
                Text = "Attendance Records",
                Font = AppTheme.HeadingFont(13.5f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(24, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblAttDesc = new Label
            {
                Text = "Review your daily Time In, Time Out, overtime hours, and leave logs.",
                Font = AppTheme.LabelFont(9.5f),
                ForeColor = AppTheme.MutedText,
                Location = new Point(24, 56),
                Size = new Size(320, 48),
                BackColor = Color.Transparent
            };

            Button btnViewAttendance = new Button
            {
                Text = "VIEW MY ATTENDANCE",
                Location = new Point(24, 126),
                Size = new Size(320, 42)
            };
            AppTheme.StylePrimaryButton(btnViewAttendance);
            btnViewAttendance.Click += (s, e) => currentEmployee.viewAttendance();

            attendanceCard.Controls.Add(lblAttTitle);
            attendanceCard.Controls.Add(lblAttDesc);
            attendanceCard.Controls.Add(btnViewAttendance);

            Panel payrollCard = AppTheme.CreateRoundedCard(16);
            payrollCard.Location = new Point(392, 258);
            payrollCard.Size = new Size(368, 195);

            Label lblPayTitle = new Label
            {
                Text = "Payroll Statements",
                Font = AppTheme.HeadingFont(13.5f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(24, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblPayDesc = new Label
            {
                Text = "Inspect your finalized pay periods, basic pay, overtime pay, and gross earnings.",
                Font = AppTheme.LabelFont(9.5f),
                ForeColor = AppTheme.MutedText,
                Location = new Point(24, 56),
                Size = new Size(320, 48),
                BackColor = Color.Transparent
            };

            Button btnViewPayroll = new Button
            {
                Text = "VIEW MY PAYROLL",
                Location = new Point(24, 126),
                Size = new Size(320, 42)
            };
            AppTheme.StyleSecondaryButton(btnViewPayroll);
            btnViewPayroll.Click += (s, e) => currentEmployee.viewPayroll();

            payrollCard.Controls.Add(lblPayTitle);
            payrollCard.Controls.Add(lblPayDesc);
            payrollCard.Controls.Add(btnViewPayroll);

            mainContainer.Controls.Add(profileCard);
            mainContainer.Controls.Add(attendanceCard);
            mainContainer.Controls.Add(payrollCard);

            Controls.Add(mainContainer);
            Controls.Add(topBanner);

            Resize += (s, e) => CenterContainer();
            Shown += (s, e) => CenterContainer();
        }

        private void CenterContainer()
        {
            int availableHeight = ClientSize.Height - topBanner.Height;
            int x = Math.Max(20, (ClientSize.Width - mainContainer.Width) / 2);
            int y = topBanner.Height + Math.Max(20, (availableHeight - mainContainer.Height) / 2);
            mainContainer.Location = new Point(x, y);
        }

        private void AddProfileField(Panel parent, string labelText, string valueText, int x, int y)
        {
            Label lblCaption = new Label
            {
                Text = labelText,
                Font = AppTheme.LabelFont(8f, bold: true),
                ForeColor = AppTheme.MutedText,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblValue = new Label
            {
                Text = valueText,
                Font = AppTheme.SubheadingFont(11f),
                ForeColor = AppTheme.InkDark,
                Location = new Point(x, y + 20),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            parent.Controls.Add(lblCaption);
            parent.Controls.Add(lblValue);
        }
    }
}