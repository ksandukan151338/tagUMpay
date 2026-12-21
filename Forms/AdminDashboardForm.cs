using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace tagUMpay
{
    public class AdminDashboardForm : Form
    {
        private readonly Admin currentAdmin;
        private Panel topBanner;
        private Panel sidebarCard;
        private Panel workspaceCard;

        private Label lblEmpCountValue;
        private Label lblPosCountValue;
        private Label lblTodayPresentValue;
        private Label lblSavedPayrollValue;

#pragma warning disable CS8618
        public AdminDashboardForm(Admin admin)
#pragma warning restore CS8618
        {
            currentAdmin = admin;
            SetupUI();
            RefreshWorkspaceMetrics();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Administrator Dashboard";
            MinimumSize = new Size(960, 620);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = AppTheme.BlushCanvas;

            topBanner = AppTheme.CreateTopBanner(
                "Administrative Control Center",
                portalBadgeText: "ADMIN PORTAL  |  @" + currentAdmin.Username,
                onLogout: () => Close()
            );

            // Left Sidebar Card (16px radius)
            sidebarCard = AppTheme.CreateRoundedCard(16);

            Label lblNavHeading = new Label
            {
                Text = "ADMINISTRATIVE MENU",
                Font = AppTheme.LabelFont(8.5f, bold: true),
                ForeColor = AppTheme.MutedText,
                Location = new Point(22, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            sidebarCard.Controls.Add(lblNavHeading);

            int btnY = 54;
            int btnWidth = 236;
            int btnHeight = 44;
            int btnGap = 12;

            Button btnAddEmp = CreateSidebarButton("Add Employee", 22, btnY, btnWidth, btnHeight, primary: true);
            btnAddEmp.Click += (s, e) =>
            {
                currentAdmin.addEmployee();
                RefreshWorkspaceMetrics();
            };
            btnY += btnHeight + btnGap;

            Button btnUpdateEmp = CreateSidebarButton("Update Employee", 22, btnY, btnWidth, btnHeight);
            btnUpdateEmp.Click += (s, e) =>
            {
                currentAdmin.updateEmployee();
                RefreshWorkspaceMetrics();
            };
            btnY += btnHeight + btnGap;

            Button btnDeleteEmp = CreateSidebarButton("Delete Employee", 22, btnY, btnWidth, btnHeight);
            btnDeleteEmp.Click += (s, e) =>
            {
                currentAdmin.deleteEmployee();
                RefreshWorkspaceMetrics();
            };
            btnY += btnHeight + btnGap;

            Button btnAttendance = CreateSidebarButton("Record Attendance", 22, btnY, btnWidth, btnHeight);
            btnAttendance.Click += (s, e) =>
            {
                currentAdmin.recordAttendance();
                RefreshWorkspaceMetrics();
            };
            btnY += btnHeight + btnGap;

            Button btnPayroll = CreateSidebarButton("Prepare Payroll", 22, btnY, btnWidth, btnHeight);
            btnPayroll.Click += (s, e) =>
            {
                currentAdmin.preparePayroll();
                RefreshWorkspaceMetrics();
            };

            sidebarCard.Controls.Add(btnAddEmp);
            sidebarCard.Controls.Add(btnUpdateEmp);
            sidebarCard.Controls.Add(btnDeleteEmp);
            sidebarCard.Controls.Add(btnAttendance);
            sidebarCard.Controls.Add(btnPayroll);

            // Right Workspace Card (16px radius)
            workspaceCard = AppTheme.CreateRoundedCard(16);

            Label lblWelcome = new Label
            {
                Text = "Welcome back, @" + currentAdmin.Username,
                Font = AppTheme.HeadingFont(18f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(28, 24),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblSub = new Label
            {
                Text = "Admin ID #" + currentAdmin.AdminId + "  •  Manage workforce records, daily attendance logs, and period payroll runs.",
                Font = AppTheme.LabelFont(10f),
                ForeColor = AppTheme.MutedText,
                Location = new Point(30, 60),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Panel divider = new Panel
            {
                Location = new Point(28, 94),
                Size = new Size(640, 2),
                BackColor = AppTheme.SoftBorder
            };

            // Live Metric Sub-Cards inside Workspace
            Panel stat1 = CreateStatTile("ACTIVE EMPLOYEES", out lblEmpCountValue, new Point(28, 118));
            Panel stat2 = CreateStatTile("JOB POSITIONS", out lblPosCountValue, new Point(268, 118));
            Panel stat3 = CreateStatTile("PRESENT TODAY", out lblTodayPresentValue, new Point(28, 244));
            Panel stat4 = CreateStatTile("SAVED PAYROLL RUNS", out lblSavedPayrollValue, new Point(268, 244));

            workspaceCard.Controls.Add(lblWelcome);
            workspaceCard.Controls.Add(lblSub);
            workspaceCard.Controls.Add(divider);
            workspaceCard.Controls.Add(stat1);
            workspaceCard.Controls.Add(stat2);
            workspaceCard.Controls.Add(stat3);
            workspaceCard.Controls.Add(stat4);

            Controls.Add(workspaceCard);
            Controls.Add(sidebarCard);
            Controls.Add(topBanner);

            Resize += (s, e) => LayoutDashboard(divider);
            Shown += (s, e) => LayoutDashboard(divider);
        }

        private void LayoutDashboard(Panel divider)
        {
            int margin = 28;
            int gap = 22;
            int topY = topBanner.Height + margin;
            int contentHeight = Math.Max(420, ClientSize.Height - topY - margin);

            sidebarCard.Location = new Point(margin, topY);
            sidebarCard.Size = new Size(280, contentHeight);

            int workspaceX = sidebarCard.Right + gap;
            int workspaceWidth = Math.Max(520, ClientSize.Width - workspaceX - margin);
            workspaceCard.Location = new Point(workspaceX, topY);
            workspaceCard.Size = new Size(workspaceWidth, contentHeight);

            divider.Width = Math.Max(200, workspaceWidth - 56);
        }

        private Button CreateSidebarButton(string text, int x, int y, int w, int h, bool primary = false)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h)
            };

            if (primary)
                AppTheme.StylePrimaryButton(btn);
            else
                AppTheme.StyleSecondaryButton(btn);

            return btn;
        }

        private Panel CreateStatTile(string caption, out Label valueLabel, Point location)
        {
            Panel tile = AppTheme.CreateRoundedCard(12, Color.White, AppTheme.SoftBorder);
            tile.Location = location;
            tile.Size = new Size(220, 108);

            Label lblCap = new Label
            {
                Text = caption,
                Font = AppTheme.LabelFont(8f, bold: true),
                ForeColor = AppTheme.MutedText,
                Location = new Point(16, 16),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            valueLabel = new Label
            {
                Text = "--",
                Font = AppTheme.HeadingFont(22f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(14, 44),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            tile.Controls.Add(lblCap);
            tile.Controls.Add(valueLabel);
            return tile;
        }

        private void RefreshWorkspaceMetrics()
        {
            try
            {
                List<Employee> employees = EmployeeManager.GetAllEmployees();
                List<Position> positions = PositionManager.GetAllPositions();
                List<AttendanceRecord> todayLogs = AttendanceRecordManager.GetRecordsByDateRange(DateTime.Today, DateTime.Today);
                List<PayrollRecord> payrolls = PayrollRecordManager.GetAllRecords();

                lblEmpCountValue.Text = employees.Count.ToString();
                lblPosCountValue.Text = positions.Count.ToString();
                lblTodayPresentValue.Text = todayLogs.Count(r => r.Status == "Present").ToString();
                lblSavedPayrollValue.Text = payrolls.Count.ToString();
            }
            catch
            {
                lblEmpCountValue.Text = "—";
                lblPosCountValue.Text = "—";
                lblTodayPresentValue.Text = "—";
                lblSavedPayrollValue.Text = "—";
            }
        }
    }
}