using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace tagUMpay
{
    // WINDOW 1: EMPLOYEE LIST
    public class DeleteEmployeeForm : Form
    {
        private TextBox txtSearch;
        private DataGridView dgvEmployees;

#pragma warning disable CS8618
        public DeleteEmployeeForm()
#pragma warning restore CS8618
        {
            SetupUI();
            LoadEmployees();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Delete Employee";
            Size = new Size(880, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BlushCanvas;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel header = AppTheme.CreateTopBanner("Remove Employee Record", compact: true);

            Panel card = AppTheme.CreateRoundedCard(16);
            card.Location = new Point(24, header.Height + 18);
            card.Size = new Size(816, 460);

            Label lblTitle = new Label
            {
                Text = "Select an Employee to Remove",
                Font = AppTheme.HeadingFont(15f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(24, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblSearch = new Label
            {
                Text = "Search Employee (Name, ID, or Position):",
                Location = new Point(24, 54),
                AutoSize = true,
                Font = AppTheme.LabelFont(9f, bold: true),
                ForeColor = AppTheme.MidnightBurgundy,
                BackColor = Color.Transparent
            };

            txtSearch = AppTheme.CreateRoundedInputBox(card, new Point(24, 78), 768);
            txtSearch.TextChanged += (s, e) => LoadEmployees();

            dgvEmployees = new DataGridView
            {
                Location = new Point(24, 126),
                Size = new Size(768, 286),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false
            };

            AppTheme.StyleDataGridView(dgvEmployees);

            dgvEmployees.Columns.Add("EmployeeId", "Employee ID");
            dgvEmployees.Columns.Add("FullName", "Full Name");
            dgvEmployees.Columns.Add("PositionName", "Position");
            dgvEmployees.Columns.Add("ContactInfo", "Contact");
            dgvEmployees.Columns.Add("EmploymentStatus", "Employment Status");

            dgvEmployees.CellClick += DgvEmployees_CellClick;

            Label lblInstruction = new Label
            {
                Text = "Click any employee row to review and confirm deletion.",
                Location = new Point(24, 422),
                AutoSize = true,
                ForeColor = AppTheme.MutedText,
                Font = AppTheme.LabelFont(8.5f),
                BackColor = Color.Transparent
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblSearch);
            card.Controls.Add(dgvEmployees);
            card.Controls.Add(lblInstruction);

            Controls.Add(card);
            Controls.Add(header);
        }

        private void LoadEmployees()
        {
            dgvEmployees.Rows.Clear();

            string keyword = txtSearch.Text.Trim();

            Dictionary<int, string> positionLookup = PositionManager
                .GetAllPositions()
                .ToDictionary(p => p.PositionId, p => p.PositionName);

            foreach (Employee emp in EmployeeManager.GetAllEmployees())
            {
                string positionTitle = positionLookup.TryGetValue(emp.PositionId, out string? name)
                    ? name
                    : "Position #" + emp.PositionId;

                bool matches =
                    emp.EmployeeId.ToString().Contains(keyword) ||
                    emp.FullName.IndexOf(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    positionTitle.IndexOf(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                if (matches)
                {
                    int rowIndex = dgvEmployees.Rows.Add(
                        emp.EmployeeId,
                        emp.FullName,
                        positionTitle,
                        emp.ContactInfo,
                        emp.EmploymentStatus
                    );

                    dgvEmployees.Rows[rowIndex].Tag = emp;
                }
            }
        }

        private void DgvEmployees_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Employee? selectedEmployee =
                dgvEmployees.Rows[e.RowIndex].Tag as Employee;

            if (selectedEmployee == null)
                return;

            using (DeleteEmployeeDetailsForm deleteForm =
                new DeleteEmployeeDetailsForm(selectedEmployee))
            {
                deleteForm.ShowDialog(this);
            }

            LoadEmployees();
        }
    }


    // WINDOW 2: EMPLOYEE INFORMATION AND DELETE
    public class DeleteEmployeeDetailsForm : Form
    {
        private readonly Employee selectedEmployee;

        public DeleteEmployeeDetailsForm(Employee employee)
        {
            selectedEmployee = employee;
            SetupUI();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Employee Information";
            Size = new Size(490, 590);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.BlushCanvas;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel header = AppTheme.CreateTopBanner("Confirm Deletion", compact: true);

            Panel card = AppTheme.CreateRoundedCard(16);
            card.Location = new Point(24, header.Height + 18);
            card.Size = new Size(426, 465);

            Label lblTitle = new Label
            {
                Text = "Employee Information",
                Font = AppTheme.HeadingFont(15f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(24, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Position? position = PositionManager.GetPositionById(selectedEmployee.PositionId);
            string positionDisplay = position != null
                ? position.PositionName
                : "Position #" + selectedEmployee.PositionId;

            string extensionDisplay = string.IsNullOrWhiteSpace(selectedEmployee.NameExtension)
                ? "None"
                : selectedEmployee.NameExtension;

            string middleDisplay = string.IsNullOrWhiteSpace(selectedEmployee.MiddleName)
                ? "None"
                : selectedEmployee.MiddleName;

            string details =
                "Employee ID: " + selectedEmployee.EmployeeId + "\n\n" +
                "First Name: " + selectedEmployee.FirstName + "\n\n" +
                "Middle Name: " + middleDisplay + "\n\n" +
                "Last Name: " + selectedEmployee.LastName + "\n\n" +
                "Name Extension: " + extensionDisplay + "\n\n" +
                "Full Name: " + selectedEmployee.FullName + "\n\n" +
                "Position: " + positionDisplay + "\n\n" +
                "Contact Information: " + selectedEmployee.ContactInfo + "\n\n" +
                "Employment Status: " + selectedEmployee.EmploymentStatus + "\n\n" +
                "Username: " + selectedEmployee.Username;

            Label lblDetails = new Label
            {
                Text = details,
                Location = new Point(24, 58),
                Size = new Size(378, 330),
                Font = AppTheme.LabelFont(9.5f),
                ForeColor = AppTheme.InkDark,
                BackColor = Color.Transparent
            };

            Button btnDelete = new Button
            {
                Text = "DELETE EMPLOYEE",
                Location = new Point(24, 400),
                Size = new Size(182, 42)
            };
            AppTheme.StylePrimaryButton(btnDelete);
            btnDelete.Click += BtnDelete_Click;

            Button btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(220, 400),
                Size = new Size(182, 42)
            };
            AppTheme.StyleSecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => Close();

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDetails);
            card.Controls.Add(btnDelete);
            card.Controls.Add(btnCancel);

            Controls.Add(card);
            Controls.Add(header);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedEmployee.EmployeeId == 101)
            {
                MessageBox.Show(
                    "The default sample employee record (Employee ID: 101) is protected and cannot be deleted.",
                    "Protected Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to delete this employee?\n\n" +
                "Employee ID: " + selectedEmployee.EmployeeId + "\n" +
                "Employee Name: " + selectedEmployee.FullName,
                "Confirm Employee Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    bool result = EmployeeManager.DeleteEmployee(
                        selectedEmployee.EmployeeId
                    );

                    if (result)
                    {
                        MessageBox.Show(
                            "Employee successfully deleted!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Unable to delete employee. Employee record not found.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Database error while deleting employee: " + ex.Message,
                        "Delete Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}