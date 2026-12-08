
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace tagUMpay
{
    public partial class PayrollRecordsForm : Form
    {
        private readonly bool isAdmin;
        private readonly Employee currentEmployee;

        // Holds payroll records generated but not yet saved.
        private List<PayrollRecord> generatedPayrollRecords =
            new List<PayrollRecord>();

        public PayrollRecordsForm() : this(true, null)
        {
        }

        public PayrollRecordsForm(bool isAdmin)
            : this(isAdmin, null)
        {
        }

        public PayrollRecordsForm(bool isAdmin, Employee currentEmployee)
        {
            InitializeComponent();

            this.isAdmin = isAdmin;
            this.currentEmployee = currentEmployee;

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
            }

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

            // Add an All Employees option.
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

        // CLEAR THE PAYROLL TABLE
        private void ClearPayrollTable()
        {
            dgvPayroll.Rows.Clear();
            lblTotalGross.Text = "Total Gross Pay: ₱0.00";
        }

        // GENERATE PAYROLL
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
            {
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The starting date cannot be later than the ending date.",
                    "Invalid Payroll Period",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!(cmbEmployee.SelectedItem is Employee selectedEmployee))
            {
                MessageBox.Show(
                    "Please select an employee.",
                    "Employee Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            ClearPayrollTable();
            generatedPayrollRecords.Clear();

            List<Employee> employeesToProcess =
                new List<Employee>();

            if (selectedEmployee.EmployeeId == 0)
            {
                employeesToProcess = EmployeeManager.GetAllEmployees();
            }
            else
            {
                employeesToProcess.Add(selectedEmployee);
            }

            decimal totalGrossPay = 0m;
            int employeesWithoutPosition = 0;

            foreach (Employee employee in employeesToProcess)
            {
                Position position =
                    PositionManager.GetPositionById(employee.PositionId);

                // Do not calculate payroll without a valid position.
                if (position == null)
                {
                    employeesWithoutPosition++;
                    continue;
                }

                List<AttendanceRecord> attendanceRecords =
                    AttendanceRecordManager.GetRecordsByDateRange(
                        dtpFrom.Value.Date,
                        dtpTo.Value.Date);

                int daysWorked = 0;
                int daysAbsent = 0;
                decimal overtimeHours = 0m;

                foreach (AttendanceRecord attendance in attendanceRecords)
                {
                    if (attendance.EmployeeId != employee.EmployeeId)
                    {
                        continue;
                    }

                    if (attendance.Status == "Present")
                    {
                        daysWorked++;
                        overtimeHours += attendance.OvertimeHours;
                    }
                    else if (attendance.Status == "Absent")
                    {
                        daysAbsent++;
                    }
                }

                decimal basicPay =
                    daysWorked * position.DailyRate;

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
                    payroll.DaysAbsent,
                    payroll.OvertimeHours.ToString("0.00"),
                    payroll.BasicPay.ToString("N2"),
                    payroll.OvertimePay.ToString("N2"),
                    payroll.GrossPay.ToString("N2")
                );

                totalGrossPay += grossPay;
            }

            lblTotalGross.Text =
                "Total Gross Pay: ₱" + totalGrossPay.ToString("N2");

            if (employeesToProcess.Count == 0)
            {
                MessageBox.Show(
                    "There are no employee records to process.",
                    "No Employees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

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
                    MessageBoxIcon.Warning);
            }

            if (generatedPayrollRecords.Count == 0)
            {
                MessageBox.Show(
                    "No payroll records could be generated. " +
                    "Please check the employees and their assigned positions.",
                    "Payroll Not Generated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            btnSavePayroll.Enabled = true;

            MessageBox.Show(
                "Payroll generated successfully.",
                "Payroll Generation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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
                    MessageBoxIcon.Warning);

                return;
            }

            ClearPayrollTable();
            generatedPayrollRecords.Clear();

            List<PayrollRecord> savedRecords;

            if (isAdmin)
            {
                if (!(cmbEmployee.SelectedItem is Employee selectedEmployee))
                {
                    MessageBox.Show(
                        "Please select an employee.",
                        "Employee Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                savedRecords =
                    PayrollRecordManager.GetRecordsByPeriod(
                        dtpFrom.Value.Date,
                        dtpTo.Value.Date);

                if (selectedEmployee.EmployeeId != 0)
                {
                    savedRecords.RemoveAll(record =>
                        record.EmployeeId != selectedEmployee.EmployeeId);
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
                        MessageBoxIcon.Warning);

                    return;
                }

                savedRecords =
                    PayrollRecordManager.GetRecordsByEmployee(
                        currentEmployee.EmployeeId);

                savedRecords.RemoveAll(record =>
                    record.PeriodFrom.Date != dtpFrom.Value.Date ||
                    record.PeriodTo.Date != dtpTo.Value.Date);
            }

            DisplayPayrollRecords(savedRecords);

            if (savedRecords.Count == 0)
            {
                MessageBox.Show(
                    "No saved payroll records were found for this period.",
                    "No Payroll Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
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
                    payroll.DaysAbsent,
                    payroll.OvertimeHours.ToString("0.00"),
                    payroll.BasicPay.ToString("N2"),
                    payroll.OvertimePay.ToString("N2"),
                    payroll.GrossPay.ToString("N2")
                );

                totalGrossPay += payroll.GrossPay;
            }

            lblTotalGross.Text =
                "Total Gross Pay: ₱" + totalGrossPay.ToString("N2");
        }

        // SAVE GENERATED PAYROLL
        private void btnSavePayroll_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
            {
                return;
            }

            if (generatedPayrollRecords.Count == 0)
            {
                MessageBox.Show(
                    "Please generate payroll before saving.",
                    "No Generated Payroll",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to save the generated payroll records?",
                "Confirm Payroll Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            int savedCount = 0;
            int duplicateCount = 0;

            foreach (PayrollRecord payroll in generatedPayrollRecords)
            {
                bool saved =
                    PayrollRecordManager.SaveRecord(payroll);

                if (saved)
                {
                    savedCount++;
                }
                else
                {
                    duplicateCount++;
                }
            }

            MessageBox.Show(
                "Payroll saving completed.\n\n" +
                "Successfully saved: " + savedCount +
                "\nAlready existing or rejected: " + duplicateCount,
                "Payroll Saving Result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Prevent accidental saving of the same generated batch again.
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
