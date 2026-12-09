

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace tagUMpay
{
    public partial class PayrollRecordsForm : Form
    {
        private readonly bool isAdmin;
        private readonly Employee currentEmployee;

        // TEMPORARY IN-MEMORY STORAGE FOR UNSAVED GENERATED RECORDS.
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

        public PayrollRecordsForm(
            bool isAdmin,
            Employee currentEmployee)
        {
            InitializeComponent();

            this.isAdmin = isAdmin;
            this.currentEmployee = currentEmployee;

            // CREATE PAYROLL PERIOD TYPE CONTROLS
            lblPeriodType = new Label
            {
                Text = "Payroll Period Type:",
                AutoSize = true,
                Location = new Point(15, 75)
            };

            cmbPeriodType = new ComboBox
            {
                Location = new Point(150, 70),
                Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbPeriodType.Items.AddRange(new object[]
            {
                "Custom",
                "1st - 15th",
                "16th - End of Month"
            });

            cmbPeriodType.SelectedIndex = 0;

            pnlPeriod.Controls.Add(lblPeriodType);
            pnlPeriod.Controls.Add(cmbPeriodType);

            cmbPeriodType.SelectedIndexChanged +=
                cmbPeriodType_SelectedIndexChanged;

            // CREATE MONTH SELECTION CONTROLS
            lblPeriodMonth = new Label
            {
                Text = "Month:",
                AutoSize = true,
                Location = new Point(395, 75),
                Visible = false
            };

            dtpPeriodMonth = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMMM yyyy",
                ShowUpDown = false,
                Location = new Point(455, 70),
                Size = new Size(150, 28),
                Value = DateTime.Today,
                Visible = false
            };

            // ADD THE MONTH CONTROLS TO THE PERIOD PANEL
            pnlPeriod.Controls.Add(lblPeriodMonth);
            pnlPeriod.Controls.Add(dtpPeriodMonth);

            // EVENT WHEN THE SELECTED MONTH CHANGES
            dtpPeriodMonth.ValueChanged +=
                dtpPeriodMonth_ValueChanged;

            dtpFrom.Value =
                new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            dtpTo.Value = DateTime.Today;

            if (isAdmin)
            {
                LoadEmployeeChoices();
            }
            else
            {
                lblEmployee.Visible = false;
                cmbEmployee.Visible = false;

                btnGenerate.Visible = false;
                btnSavePayroll.Visible = false;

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
            }
            // SHOW SAVE PAYROLL BUTTON FOR ADMIN
            if (isAdmin)
            {
                btnSavePayroll.Visible = true;
                btnSavePayroll.Enabled = false;
                btnSavePayroll.BringToFront();
            }

            btnClose.Visible = true;
            btnClose.BringToFront();

            dgvPayroll.AllowUserToAddRows = false;
            dgvPayroll.ReadOnly = true;
            dgvPayroll.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPayroll.MultiSelect = false;

            ClearPayrollTable();
            btnSavePayroll.Enabled = false;
        }

        // LOAD EMPLOYEES INTO THE DROPDOWN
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

        // PAYROLL PERIOD SELECTION
        private void cmbPeriodType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbPeriodType.SelectedItem == null)
                return;

            string selectedPeriod =
                cmbPeriodType.SelectedItem.ToString();

            if (selectedPeriod == "Custom")
            {
                // Allow the admin to manually select the dates.
                dtpFrom.Enabled = true;
                dtpTo.Enabled = true;

                // Hide the month picker.
                lblPeriodMonth.Visible = false;
                dtpPeriodMonth.Visible = false;
            }
            else
            {
                // Preset periods automatically set the dates.
                dtpFrom.Enabled = false;
                dtpTo.Enabled = false;

                // Show the month picker.
                lblPeriodMonth.Visible = true;
                dtpPeriodMonth.Visible = true;

                // Calculate the selected payroll period.
                SetStandardPayrollPeriod();
            }
        }

        // SET THE DATES BASED ON THE SELECTED MONTH AND PERIOD
        private void SetStandardPayrollPeriod()
        {
            if (cmbPeriodType.SelectedItem == null)
                return;

            DateTime selectedMonth = dtpPeriodMonth.Value;

            string selectedPeriod =
                cmbPeriodType.SelectedItem.ToString();

            // FIRST HALF: 1ST TO 15TH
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

            // SECOND HALF: 16TH TO LAST DAY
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

        // UPDATE PAYROLL DATES WHEN THE SELECTED MONTH CHANGES
        private void dtpPeriodMonth_ValueChanged(
            object sender, EventArgs e)
        {
            SetStandardPayrollPeriod();
        }

        // CLEAR THE PAYROLL TABLE
        private void ClearPayrollTable()
        {
            dgvPayroll.Rows.Clear();

            lblTotalGross.Text =
                "Total Gross Pay: ₱0.00";
        }

        // GENERATE PAYROLL
        private void btnGenerate_Click(object sender, EventArgs e)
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

            // Get attendance records for the selected date range.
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

                // Present days and Paid Leave days are paid.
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

        // VIEW PREVIOUSLY SAVED PAYROLL
        private void btnView_Click(object sender, EventArgs e)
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
                    record.PeriodFrom.Date != dtpFrom.Value.Date ||
                    record.PeriodTo.Date != dtpTo.Value.Date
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

        // DISPLAY SAVED PAYROLL RECORDS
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

        // SAVE GENERATED PAYROLL
        private void btnSavePayroll_Click(object sender, EventArgs e)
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

        // CLOSE FORM
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
