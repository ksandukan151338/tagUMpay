using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace tagUMpay
{
    public partial class PayrollRecordsForm : Form
    {
        private readonly bool isAdmin;
        private readonly Employee? currentEmployee;

        private List<PayrollRecord> generatedPayrollRecords =
            new List<PayrollRecord>();

        private Label lblPeriodType;
        private ComboBox cmbPeriodType;
        private Label lblPeriodMonth;
        private DateTimePicker dtpPeriodMonth;

        public PayrollRecordsForm() : this(true, null)
        {
        }

        public PayrollRecordsForm(bool isAdmin)
            : this(isAdmin, null)
        {
        }

#pragma warning disable CS8618
        public PayrollRecordsForm(
            bool isAdmin,
            Employee? currentEmployee)
#pragma warning restore CS8618
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            this.currentEmployee = currentEmployee;

            ApplyThemeStyles();

            lblPeriodType = new Label
            {
                Text = "Payroll Period Type:",
                AutoSize = true,
                ForeColor = AppTheme.MidnightBurgundy,
                Font = AppTheme.LabelFont(9f, bold: true)
            };

            cmbPeriodType = new ComboBox
            {
                Size = new Size(210, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.InputFont()
            };

            if (isAdmin)
            {
                cmbPeriodType.Items.AddRange(new object[]
                {
                    "Custom",
                    "1st - 15th",
                    "16th - End of Month"
                });
            }
            else
            {
                cmbPeriodType.Items.AddRange(new object[]
                {
                    "All Periods",
                    "Custom",
                    "1st - 15th",
                    "16th - End of Month"
                });
            }

            pnlPeriod.Controls.Add(lblPeriodType);
            pnlPeriod.Controls.Add(cmbPeriodType);

            lblPeriodMonth = new Label
            {
                Text = "Month:",
                AutoSize = true,
                Visible = false,
                ForeColor = AppTheme.MidnightBurgundy,
                Font = AppTheme.LabelFont(9f, bold: true)
            };

            dtpPeriodMonth = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMMM yyyy",
                ShowUpDown = false,
                Size = new Size(165, 28),
                Value = DateTime.Today,
                Visible = false
            };

            pnlPeriod.Controls.Add(lblPeriodMonth);
            pnlPeriod.Controls.Add(dtpPeriodMonth);

            dtpFrom.Value =
                new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;

            dgvPayroll.AllowUserToAddRows = false;
            dgvPayroll.ReadOnly = true;
            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayroll.MultiSelect = false;

            btnClose.Visible = true;
            btnClose.BringToFront();

            if (isAdmin)
            {
                LoadEmployeeChoices();

                lblEmployee.Location = new Point(15, 12);
                cmbEmployee.Location = new Point(15, lblEmployee.Bottom + 5);

                lblFrom.Location = new Point(cmbEmployee.Right + 15, 12);
                dtpFrom.Location = new Point(cmbEmployee.Right + 15, lblFrom.Bottom + 5);

                lblTo.Location = new Point(dtpFrom.Right + 15, 12);
                dtpTo.Location = new Point(dtpFrom.Right + 15, lblTo.Bottom + 5);

                btnGenerate.Location = new Point(dtpTo.Right + 18, dtpTo.Top - 2);
                btnView.Location = new Point(btnGenerate.Right + 10, dtpTo.Top - 2);

                int row2Top = cmbEmployee.Bottom + 14;
                lblPeriodType.Location = new Point(15, row2Top + 4);
                cmbPeriodType.Location = new Point(lblPeriodType.Right + 10, row2Top);

                lblPeriodMonth.Location = new Point(cmbPeriodType.Right + 20, row2Top + 4);
                dtpPeriodMonth.Location = new Point(lblPeriodMonth.Right + 10, row2Top);

                pnlPeriod.Height = cmbPeriodType.Bottom + 16;

                cmbPeriodType.SelectedIndex = 0;
                cmbPeriodType.SelectedIndexChanged += cmbPeriodType_SelectedIndexChanged;
                dtpPeriodMonth.ValueChanged += dtpPeriodMonth_ValueChanged;

                btnSavePayroll.Visible = true;
                btnSavePayroll.Enabled = false;
                btnSavePayroll.BringToFront();
                ClearPayrollTable();
            }
            else
            {
                lblEmployee.Visible = false;
                cmbEmployee.Visible = false;
                btnGenerate.Visible = false;
                btnSavePayroll.Visible = false;
                btnView.Visible = false;

                if (currentEmployee == null)
                {
                    MessageBox.Show(
                        "Employee information is unavailable.",
                        "Unable to View Payroll",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    Close();
                    return;
                }

                lblFrom.Location = new Point(15, 12);
                dtpFrom.Location = new Point(15, lblFrom.Bottom + 5);

                lblTo.Location = new Point(dtpFrom.Right + 20, 12);
                dtpTo.Location = new Point(dtpFrom.Right + 20, lblTo.Bottom + 5);

                int row2Top = dtpFrom.Bottom + 14;
                lblPeriodType.Location = new Point(15, row2Top + 4);
                cmbPeriodType.Location = new Point(lblPeriodType.Right + 10, row2Top);

                lblPeriodMonth.Location = new Point(cmbPeriodType.Right + 20, row2Top + 4);
                dtpPeriodMonth.Location = new Point(lblPeriodMonth.Right + 10, row2Top);

                pnlPeriod.Height = cmbPeriodType.Bottom + 16;

                cmbPeriodType.SelectedIndex = 0;
                cmbPeriodType.SelectedIndexChanged += cmbPeriodType_SelectedIndexChanged;
                dtpPeriodMonth.ValueChanged += dtpPeriodMonth_ValueChanged;
                dtpFrom.ValueChanged += EmployeeDateFilter_ValueChanged;
                dtpTo.ValueChanged += EmployeeDateFilter_ValueChanged;

                ApplyEmployeePayrollFilter();
            }
        }

        private void ApplyThemeStyles()
        {
            BackColor = AppTheme.BlushCanvas;

            Panel topBanner = AppTheme.CreateTopBanner(
                isAdmin ? "Payroll Preparation & Disbursement" : "My Payroll Statements",
                compact: true
            );
            Controls.Add(topBanner);
            topBanner.SendToBack();

            pnlPeriod.BackColor = AppTheme.PowderWhite;

            AppTheme.StyleDataGridView(dgvPayroll);
            AppTheme.StylePrimaryButton(btnGenerate);
            AppTheme.StyleSecondaryButton(btnView);
            AppTheme.StylePrimaryButton(btnSavePayroll);
            AppTheme.StyleSecondaryButton(btnClose);

            lblTotalGross.ForeColor = AppTheme.MidnightBurgundy;
            lblTotalGross.Font = AppTheme.HeadingFont(12f);
        }

        private void LoadEmployeeChoices()
        {
            List<Employee> employeeChoices =
                EmployeeManager.GetAllEmployees();

            Employee allEmployees = new Employee
            {
                EmployeeId = 0,
                FirstName = "All",
                MiddleName = "",
                LastName = "Employees",
                PositionId = 0
            };

            employeeChoices.Insert(0, allEmployees);

            cmbEmployee.DataSource = null;
            cmbEmployee.DisplayMember = "FullName";
            cmbEmployee.ValueMember = "EmployeeId";
            cmbEmployee.DataSource = employeeChoices;
            cmbEmployee.SelectedIndex = 0;
        }

        private void EmployeeDateFilter_ValueChanged(object? sender, EventArgs e)
        {
            if (!isAdmin && cmbPeriodType.SelectedItem?.ToString() == "Custom")
            {
                ApplyEmployeePayrollFilter();
            }
        }

        private void cmbPeriodType_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            if (cmbPeriodType.SelectedItem == null)
                return;

            string selectedPeriod =
                cmbPeriodType.SelectedItem.ToString() ?? "Custom";

            if (selectedPeriod == "All Periods")
            {
                dtpFrom.Enabled = false;
                dtpTo.Enabled = false;
                lblPeriodMonth.Visible = false;
                dtpPeriodMonth.Visible = false;

                if (!isAdmin)
                    ApplyEmployeePayrollFilter();
            }
            else if (selectedPeriod == "Custom")
            {
                dtpFrom.Enabled = true;
                dtpTo.Enabled = true;
                lblPeriodMonth.Visible = false;
                dtpPeriodMonth.Visible = false;

                if (!isAdmin)
                    ApplyEmployeePayrollFilter();
            }
            else
            {
                dtpFrom.Enabled = false;
                dtpTo.Enabled = false;
                lblPeriodMonth.Visible = true;
                dtpPeriodMonth.Visible = true;

                SetStandardPayrollPeriod();

                if (!isAdmin)
                    ApplyEmployeePayrollFilter();
            }
        }

        private void SetStandardPayrollPeriod()
        {
            if (cmbPeriodType.SelectedItem == null)
                return;

            DateTime selectedMonth = dtpPeriodMonth.Value;
            string selectedPeriod =
                cmbPeriodType.SelectedItem.ToString() ?? "";

            if (selectedPeriod == "1st - 15th")
            {
                dtpFrom.Value = new DateTime(
                    selectedMonth.Year,
                    selectedMonth.Month,
                    1
                );
                dtpTo.Value = new DateTime(
                    selectedMonth.Year,
                    selectedMonth.Month,
                    15
                );
            }
            else if (selectedPeriod == "16th - End of Month")
            {
                dtpFrom.Value = new DateTime(
                    selectedMonth.Year,
                    selectedMonth.Month,
                    16
                );
                dtpTo.Value = new DateTime(
                    selectedMonth.Year,
                    selectedMonth.Month,
                    DateTime.DaysInMonth(
                        selectedMonth.Year,
                        selectedMonth.Month
                    )
                );
            }
        }

        private void dtpPeriodMonth_ValueChanged(
            object? sender, EventArgs e)
        {
            SetStandardPayrollPeriod();

            if (!isAdmin)
            {
                ApplyEmployeePayrollFilter();
            }
        }

        private void ApplyEmployeePayrollFilter()
        {
            if (isAdmin || currentEmployee == null)
                return;

            ClearPayrollTable();

            List<PayrollRecord> savedRecords =
                PayrollRecordManager.GetRecordsByEmployee(
                    currentEmployee.EmployeeId
                );

            string selectedPeriod =
                cmbPeriodType.SelectedItem?.ToString() ?? "All Periods";

            if (selectedPeriod != "All Periods")
            {
                if (dtpFrom.Value.Date <= dtpTo.Value.Date)
                {
                    savedRecords.RemoveAll(record =>
                        record.PeriodTo.Date < dtpFrom.Value.Date ||
                        record.PeriodFrom.Date > dtpTo.Value.Date
                    );
                }
                else
                {
                    savedRecords.Clear();
                }
            }

            DisplayPayrollRecords(savedRecords);
        }

        private void ClearPayrollTable()
        {
            dgvPayroll.Rows.Clear();
            lblTotalGross.Text =
                "Total Gross Pay: ₱0.00";
        }

        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            if (!isAdmin)
                return;

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The starting date cannot be later than the ending date.",
                    "Invalid Payroll Period",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!(cmbEmployee.SelectedItem is Employee selectedEmployee))
            {
                MessageBox.Show(
                    "Please select an employee.",
                    "Employee Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ClearPayrollTable();
            generatedPayrollRecords.Clear();

            List<Employee> employeesToProcess =
                new List<Employee>();

            if (selectedEmployee.EmployeeId == 0)
            {
                employeesToProcess =
                    EmployeeManager.GetAllEmployees();
            }
            else
            {
                employeesToProcess.Add(selectedEmployee);
            }

            decimal totalGrossPay = 0m;
            int employeesWithoutPosition = 0;

            List<AttendanceRecord> attendanceRecords =
                AttendanceRecordManager.GetRecordsByDateRange(
                    dtpFrom.Value.Date,
                    dtpTo.Value.Date
                );

            foreach (Employee employee in employeesToProcess)
            {
                Position position =
                    PositionManager.GetPositionById(
                        employee.PositionId
                    );

                if (position == null)
                {
                    employeesWithoutPosition++;
                    continue;
                }

                int daysWorked = 0;
                int daysPaidLeave = 0;
                int daysAbsent = 0;
                decimal overtimeHours = 0m;

                foreach (AttendanceRecord attendance in attendanceRecords)
                {
                    if (attendance.EmployeeId != employee.EmployeeId)
                        continue;

                    if (attendance.Status == "Present")
                    {
                        daysWorked++;
                        overtimeHours +=
                            attendance.OvertimeHours;
                    }
                    else if (attendance.Status == "Paid Leave")
                    {
                        daysPaidLeave++;
                    }
                    else if (attendance.Status == "Absent")
                    {
                        daysAbsent++;
                    }
                }

                int totalPaidDays =
                    daysWorked + daysPaidLeave;
                decimal basicPay =
                    totalPaidDays * position.DailyRate;
                decimal overtimePay =
                    overtimeHours * position.OvertimeRate;
                decimal grossPay =
                    basicPay + overtimePay;

                PayrollRecord payroll = new PayrollRecord
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeName = employee.FullName,
                    PeriodFrom = dtpFrom.Value.Date,
                    PeriodTo = dtpTo.Value.Date,
                    DaysWorked = daysWorked,
                    DaysPaidLeave = daysPaidLeave,
                    DaysAbsent = daysAbsent,
                    OvertimeHours = overtimeHours,
                    BasicPay = basicPay,
                    OvertimePay = overtimePay,
                    GrossPay = grossPay
                };

                generatedPayrollRecords.Add(payroll);

                dgvPayroll.Rows.Add(
                    payroll.PeriodFrom.ToString("MMM d") +
                    " - " +
                    payroll.PeriodTo.ToString("MMM d, yyyy"),
                    payroll.EmployeeName,
                    payroll.DaysWorked,
                    payroll.DaysPaidLeave,
                    payroll.DaysAbsent,
                    payroll.OvertimeHours.ToString("0.00"),
                    payroll.BasicPay.ToString("N2"),
                    payroll.OvertimePay.ToString("N2"),
                    payroll.GrossPay.ToString("N2")
                );

                totalGrossPay += grossPay;
            }

            lblTotalGross.Text =
                "Total Gross Pay: ₱" +
                totalGrossPay.ToString("N2");

            if (employeesToProcess.Count == 0)
            {
                MessageBox.Show(
                    "There are no employee records to process.",
                    "No Employees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (employeesWithoutPosition > 0)
            {
                MessageBox.Show(
                    employeesWithoutPosition +
                    " employee(s) were skipped because their Position ID " +
                    "does not match an available position.",
                    "Some Employees Were Skipped",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            if (generatedPayrollRecords.Count == 0)
            {
                MessageBox.Show(
                    "No payroll records could be generated. " +
                    "Please check the employees and their assigned positions.",
                    "Payroll Not Generated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            btnSavePayroll.Enabled = true;

            MessageBox.Show(
                "Payroll generated successfully.\n\n" +
                "Remember to click Save Payroll to store these records.",
                "Payroll Generation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The starting date cannot be later than the ending date.",
                    "Invalid Payroll Period",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ClearPayrollTable();
            generatedPayrollRecords.Clear();
            btnSavePayroll.Enabled = false;

            List<PayrollRecord> savedRecords;

            if (isAdmin)
            {
                if (!(cmbEmployee.SelectedItem is Employee selectedEmployee))
                {
                    MessageBox.Show(
                        "Please select an employee.",
                        "Employee Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                savedRecords =
                    PayrollRecordManager.GetRecordsByPeriod(
                        dtpFrom.Value.Date,
                        dtpTo.Value.Date
                    );

                if (selectedEmployee.EmployeeId != 0)
                {
                    savedRecords.RemoveAll(record =>
                        record.EmployeeId != selectedEmployee.EmployeeId
                    );
                }
            }
            else
            {
                if (currentEmployee == null)
                {
                    MessageBox.Show(
                        "Employee information is unavailable.",
                        "Unable to View Payroll",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                savedRecords =
                    PayrollRecordManager.GetRecordsByEmployee(
                        currentEmployee.EmployeeId
                    );

                savedRecords.RemoveAll(record =>
                    record.PeriodTo.Date < dtpFrom.Value.Date ||
                    record.PeriodFrom.Date > dtpTo.Value.Date
                );
            }

            DisplayPayrollRecords(savedRecords);

            if (savedRecords.Count == 0)
            {
                MessageBox.Show(
                    "No saved payroll records were found for this period.",
                    "No Payroll Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void DisplayPayrollRecords(
            List<PayrollRecord> records)
        {
            decimal totalGrossPay = 0m;

            foreach (PayrollRecord payroll in records)
            {
                dgvPayroll.Rows.Add(
                    payroll.PeriodFrom.ToString("MMM d") +
                    " - " +
                    payroll.PeriodTo.ToString("MMM d, yyyy"),
                    payroll.EmployeeName,
                    payroll.DaysWorked,
                    payroll.DaysPaidLeave,
                    payroll.DaysAbsent,
                    payroll.OvertimeHours.ToString("0.00"),
                    payroll.BasicPay.ToString("N2"),
                    payroll.OvertimePay.ToString("N2"),
                    payroll.GrossPay.ToString("N2")
                );

                totalGrossPay += payroll.GrossPay;
            }

            lblTotalGross.Text =
                "Total Gross Pay: ₱" +
                totalGrossPay.ToString("N2");
        }

        private void btnSavePayroll_Click(object? sender, EventArgs e)
        {
            if (!isAdmin)
                return;

            if (generatedPayrollRecords.Count == 0)
            {
                MessageBox.Show(
                    "Please generate payroll before saving.",
                    "No Generated Payroll",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to save the generated payroll records?",
                "Confirm Payroll Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            int savedCount = 0;
            int duplicateCount = 0;

            foreach (PayrollRecord payroll in generatedPayrollRecords)
            {
                bool saved =
                    PayrollRecordManager.SaveRecord(payroll);

                if (saved)
                    savedCount++;
                else
                    duplicateCount++;
            }

            MessageBox.Show(
                "Payroll saving completed.\n\n" +
                "Successfully saved: " + savedCount +
                "\nAlready existing or rejected: " + duplicateCount,
                "Payroll Saving Result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            generatedPayrollRecords.Clear();
            btnSavePayroll.Enabled = false;
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}