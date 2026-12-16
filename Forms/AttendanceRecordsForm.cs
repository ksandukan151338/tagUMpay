using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace tagUMpay
{
    public partial class AttendanceRecordsForm : Form
    {
        private readonly bool isAdmin;
        private readonly Employee? currentEmployee;

        private List<Employee> attendanceEmployees =
            new List<Employee>();

        private bool isFilteringRecEmployee = false;

        public AttendanceRecordsForm() : this(true, null)
        {
        }

        public AttendanceRecordsForm(bool isAdmin) : this(isAdmin, null)
        {
        }

        public AttendanceRecordsForm(bool isAdmin, Employee? employee)
        {
            InitializeComponent();

            this.isAdmin = isAdmin;
            currentEmployee = employee;

            cmbRecEmployee.DropDownStyle = ComboBoxStyle.DropDown;
            cmbRecEmployee.AutoCompleteMode = AutoCompleteMode.None;
            cmbRecEmployee.AutoCompleteSource = AutoCompleteSource.None;
            cmbRecEmployee.FormattingEnabled = true;
            cmbRecEmployee.Format += cmbRecEmployee_Format;
            cmbRecEmployee.TextUpdate += cmbRecEmployee_TextUpdate;
            cmbRecEmployee.DropDownClosed += cmbRecEmployee_DropDownClosed;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[]
            {
                "Time In",
                "Time Out",
                "Mark Absent",
                "Paid Leave"
            });

            cmbStatus.SelectedIndex = 0;

            lblStatus.Text = "Attendance Action";

            // Start the time picker at the current computer time.
            dtpTime.Value = DateTime.Now;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            UpdateTimeInputForAction();

            dtpFrom.Value = DateTime.Today.AddDays(-14);
            dtpTo.Value = DateTime.Today;

            LoadEmployeeChoices();

            cmbEmployee.SelectedIndexChanged +=
                FilterControls_ValueChanged;

            dtpFrom.ValueChanged +=
                FilterControls_ValueChanged;

            dtpTo.ValueChanged +=
                FilterControls_ValueChanged;

            if (!isAdmin)
            {
                grpRecord.Visible = false;
                lblEmployee.Visible = false;
                cmbEmployee.Visible = false;

                // Reposition the From and To date filters to the left side
                lblFrom.Location = new Point(19, 12);
                dtpFrom.Location = new Point(19, lblFrom.Bottom + 6);
                lblTo.Location = new Point(dtpFrom.Right + 24, 12);
                dtpTo.Location = new Point(dtpFrom.Right + 24, lblTo.Bottom + 6);

                // Default the range to the full current month
                dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpTo.Value = DateTime.Today;
            }

            // Dynamically adjust pnlFilter height so dgvAttendance never overlaps the DateTimePickers
            pnlFilter.Height = dtpFrom.Bottom + 16;

            LoadAttendanceRecords();
        }

        private void cmbStatus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateTimeInputForAction();
        }

        private void UpdateTimeInputForAction()
        {
            string action = cmbStatus.Text;

            if (action == "Time In")
            {
                lblTime.Text = "Time In";
                dtpTime.Enabled = true;
            }
            else if (action == "Time Out")
            {
                lblTime.Text = "Time Out";
                dtpTime.Enabled = true;
            }
            else
            {
                lblTime.Text = "Time (Not required)";
                dtpTime.Enabled = false;
            }
        }

        // LOAD EMPLOYEES INTO THE COMBOBOXES
        private void LoadEmployeeChoices()
        {
            try
            {
                cmbEmployee.Items.Clear();
                cmbEmployee.Items.Add("All Employees");

                attendanceEmployees =
                    EmployeeManager.GetAllEmployees();

                foreach (Employee employee in attendanceEmployees)
                {
                    cmbEmployee.Items.Add(employee);
                }

                ResetRecEmployeeDropdown();

                if (cmbEmployee.Items.Count > 0)
                    cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load employees from the database: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ResetRecEmployeeDropdown()
        {
            isFilteringRecEmployee = true;

            cmbRecEmployee.BeginUpdate();
            cmbRecEmployee.Items.Clear();

            foreach (Employee employee in attendanceEmployees)
            {
                cmbRecEmployee.Items.Add(employee);
            }

            cmbRecEmployee.EndUpdate();

            if (cmbRecEmployee.Items.Count > 0)
            {
                cmbRecEmployee.SelectedIndex = 0;
            }
            else
            {
                cmbRecEmployee.Text = string.Empty;
            }

            isFilteringRecEmployee = false;
        }

        private Employee? ResolveSelectedRecEmployee()
        {
            if (cmbRecEmployee.SelectedItem is Employee selectedEmployee)
            {
                return selectedEmployee;
            }

            string typed = cmbRecEmployee.Text.Trim();
            if (string.IsNullOrWhiteSpace(typed))
            {
                return null;
            }

            // 1. Exact ID match
            if (int.TryParse(typed, out int typedId))
            {
                Employee? byId = attendanceEmployees.FirstOrDefault(emp => emp.EmployeeId == typedId);
                if (byId != null)
                    return byId;
            }

            // 2. Exact formatted string ("101 - Juan D. Cruz") or exact FullName match
            Employee? exactMatch = attendanceEmployees.FirstOrDefault(emp =>
                string.Equals(
                    emp.EmployeeId + " - " + emp.FullName,
                    typed,
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    emp.FullName,
                    typed,
                    StringComparison.OrdinalIgnoreCase));

            if (exactMatch != null)
                return exactMatch;

            // 3. Unique partial match on ID or FullName
            List<Employee> partialMatches = attendanceEmployees.Where(emp =>
                emp.FullName.IndexOf(typed, StringComparison.OrdinalIgnoreCase) >= 0 ||
                emp.EmployeeId.ToString().Contains(typed)).ToList();

            if (partialMatches.Count == 1)
                return partialMatches[0];

            return null;
        }

        // AUTOMATIC FILTERING
        private void FilterControls_ValueChanged(
            object? sender, EventArgs e)
        {
            LoadAttendanceRecords();
        }

        // LOAD ATTENDANCE RECORDS
        private void LoadAttendanceRecords()
        {
            dgvAttendance.Rows.Clear();

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                UpdateAttendanceSummary(new List<AttendanceRecord>());
                return;
            }

            try
            {
                var records =
                    AttendanceRecordManager.GetRecordsByDateRange(
                        dtpFrom.Value.Date,
                        dtpTo.Value.Date
                    );

                if (!isAdmin && currentEmployee != null)
                {
                    records = records.FindAll(record =>
                        record.EmployeeId == currentEmployee.EmployeeId
                    );
                }
                else if (isAdmin &&
                         cmbEmployee.SelectedItem is Employee selectedEmployee)
                {
                    records = records.FindAll(record =>
                        record.EmployeeId == selectedEmployee.EmployeeId
                    );
                }

                records = records
                    .OrderBy(record => record.AttendanceDate)
                    .ToList();

                Dictionary<int, string> employeeNames = EmployeeManager
                    .GetAllEmployees()
                    .ToDictionary(emp => emp.EmployeeId, emp => emp.FullName);

                foreach (AttendanceRecord record in records)
                {
                    string employeeName = employeeNames.TryGetValue(record.EmployeeId, out string? name)
                        ? name
                        : "Unknown Employee";

                    string timeIn = record.TimeIn.HasValue
                        ? record.TimeIn.Value.ToString("hh:mm tt")
                        : "--";

                    string timeOut = record.TimeOut.HasValue
                        ? record.TimeOut.Value.ToString("hh:mm tt")
                        : "--";

                    dgvAttendance.Rows.Add(
                        record.AttendanceDate.ToString("yyyy-MM-dd"),
                        employeeName,
                        timeIn,
                        timeOut,
                        record.OvertimeHours.ToString("0.00"),
                        record.Status
                    );
                }

                UpdateAttendanceSummary(records);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load attendance records: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // UPDATE DAYS WORKED AND ABSENCES
        private void UpdateAttendanceSummary(
            List<AttendanceRecord> records)
        {
            int daysWorked = records.Count(record =>
                record.Status == "Present"
            );

            int paidLeaveDays = records.Count(record =>
                record.Status == "Paid Leave"
            );

            int daysAbsent = records.Count(record =>
                record.Status == "Absent"
            );

            lblDaysWorked.Text =
                "Days Worked: " + daysWorked;

            lblDaysAbsent.Text =
                "Total Absences: " + daysAbsent;

            // Include paid leave in the worked/paid-day summary.
            // The payroll grid will also show paid leave separately.
            lblDaysWorked.Text +=
                " | Paid Leave: " + paidLeaveDays;
        }

        // SAVE ATTENDANCE RECORD
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!isAdmin)
            {
                MessageBox.Show(
                    "You are not authorized to record attendance.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Employee? selectedEmployee = ResolveSelectedRecEmployee();

            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Please select or enter a valid employee from the list.",
                    "Invalid Employee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cmbRecEmployee.Focus();
                return;
            }

            string action = cmbStatus.Text;
            DateTime attendanceDate = dtpRecDate.Value.Date;

            try
            {
                AttendanceRecord? existingRecord =
                    AttendanceRecordManager.GetRecordsByEmployee(
                        selectedEmployee.EmployeeId
                    ).Find(record =>
                        record.AttendanceDate.Date == attendanceDate
                    );

                AttendanceRecord newRecord = new AttendanceRecord
                {
                    EmployeeId = selectedEmployee.EmployeeId,
                    AttendanceDate = attendanceDate
                };

                // TIME IN
                if (action == "Time In")
                {
                    if (existingRecord != null &&
                        existingRecord.Status == "Present" &&
                        existingRecord.TimeIn != null)
                    {
                        MessageBox.Show(
                            "This employee already has a Time In record for this date.",
                            "Duplicate Time In",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    newRecord.Status = "Present";

                    newRecord.TimeIn =
                        attendanceDate.Add(dtpTime.Value.TimeOfDay);

                    // Preserve an existing Time Out if one is present.
                    if (existingRecord != null &&
                        existingRecord.Status == "Present")
                    {
                        newRecord.TimeOut = existingRecord.TimeOut;
                    }
                }

                // TIME OUT
                else if (action == "Time Out")
                {
                    if (existingRecord == null ||
                        existingRecord.Status != "Present" ||
                        existingRecord.TimeIn == null)
                    {
                        MessageBox.Show(
                            "The employee must have a Time In record before recording Time Out.",
                            "Missing Time In",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    if (existingRecord.TimeOut != null)
                    {
                        MessageBox.Show(
                            "This employee already has a Time Out record for this date.",
                            "Duplicate Time Out",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    DateTime selectedTimeOut =
                        attendanceDate.Add(dtpTime.Value.TimeOfDay);

                    if (selectedTimeOut <= existingRecord.TimeIn.Value)
                    {
                        MessageBox.Show(
                            "Time Out cannot be earlier than or equal to Time In.",
                            "Invalid Time",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    newRecord.Status = "Present";

                    // Preserve the existing Time In.
                    newRecord.TimeIn = existingRecord.TimeIn;
                    newRecord.TimeOut = selectedTimeOut;
                }

                // MARK ABSENT
                else if (action == "Mark Absent")
                {
                    newRecord.Status = "Absent";
                }

                // MARK PAID LEAVE
                else if (action == "Paid Leave")
                {
                    newRecord.Status = "Paid Leave";
                }
                else
                {
                    MessageBox.Show(
                        "Please select a valid attendance action.",
                        "Invalid Action",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                bool result =
                    AttendanceRecordManager.SaveRecord(newRecord);

                if (result)
                {
                    MessageBox.Show(
                        action + " successfully recorded for " +
                        selectedEmployee.FullName + ".",
                        "Attendance Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadAttendanceRecords();
                    ClearRecordFields();
                }
                else
                {
                    MessageBox.Show(
                        "Unable to save attendance. Please check the selected times.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error while saving attendance: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CLEAR RECORD INPUTS
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearRecordFields();
        }

        private void ClearRecordFields()
        {
            ResetRecEmployeeDropdown();

            dtpRecDate.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;

            // Reset the time picker to the current time.
            dtpTime.Value = DateTime.Now;
            UpdateTimeInputForAction();
        }

        private void cmbRecEmployee_Format(
            object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Employee employee)
            {
                e.Value =
                    employee.EmployeeId + " - " + employee.FullName;
            }
        }

        private void cmbRecEmployee_DropDownClosed(object? sender, EventArgs e)
        {
            if (cmbRecEmployee.SelectedItem is Employee chosen)
            {
                isFilteringRecEmployee = true;
                cmbRecEmployee.Text = chosen.EmployeeId + " - " + chosen.FullName;
                isFilteringRecEmployee = false;
            }
        }

        private void cmbRecEmployee_TextUpdate(
            object? sender, EventArgs e)
        {
            if (isFilteringRecEmployee)
                return;

            string searchText = cmbRecEmployee.Text;
            int cursorPosition = cmbRecEmployee.SelectionStart;

            List<Employee> filteredEmployees =
                attendanceEmployees.Where(employee =>
                    employee.FullName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    employee.EmployeeId.ToString().Contains(searchText)
                    ||
                    (employee.EmployeeId + " - " + employee.FullName).IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();

            isFilteringRecEmployee = true;

            cmbRecEmployee.BeginUpdate();
            cmbRecEmployee.Items.Clear();

            foreach (Employee employee in filteredEmployees)
            {
                cmbRecEmployee.Items.Add(employee);
            }

            cmbRecEmployee.EndUpdate();

            cmbRecEmployee.Text = searchText;

            cmbRecEmployee.SelectionStart = Math.Min(
                cursorPosition,
                cmbRecEmployee.Text.Length
            );

            cmbRecEmployee.SelectionLength = 0;

            cmbRecEmployee.DroppedDown =
                !string.IsNullOrWhiteSpace(searchText) &&
                filteredEmployees.Count > 0;

            isFilteringRecEmployee = false;
        }

        private void dtpRecDate_ValueChanged(
            object? sender, EventArgs e)
        {
        }

        private void label1_Click(object? sender, EventArgs e)
        {
        }
    }
}