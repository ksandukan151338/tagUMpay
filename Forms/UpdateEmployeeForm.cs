using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace tagUMpay
{
    // WINDOW 1: EMPLOYEE LIST
    public class UpdateEmployeeForm : Form
    {
        private TextBox txtSearch;
        private DataGridView dgvEmployees;

#pragma warning disable CS8618
        public UpdateEmployeeForm()
#pragma warning restore CS8618
        {
            SetupUI();
            LoadEmployees();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Update Employee";
            Size = new Size(880, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BlushCanvas;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel header = AppTheme.CreateTopBanner("Update Employee Records", compact: true);

            Panel card = AppTheme.CreateRoundedCard(16);
            card.Location = new Point(24, header.Height + 18);
            card.Size = new Size(816, 460);

            Label lblTitle = new Label
            {
                Text = "Select an Employee to Edit",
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
                Text = "Click any employee row to modify their details.",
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

            using (EditEmployeeDetailsForm editForm =
                new EditEmployeeDetailsForm(selectedEmployee))
            {
                editForm.ShowDialog(this);
            }

            LoadEmployees();
        }
    }


    // WINDOW 2: EDIT EMPLOYEE DETAILS
    public class EditEmployeeDetailsForm : Form
    {
        private readonly Employee selectedEmployee;

        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtLastName;
        private TextBox txtOtherExtension;
        private ComboBox cmbPosition;
        private TextBox txtContactInfo;
        private TextBox txtUsername;
        private TextBox txtPassword;

        private ComboBox cmbExtension;
        private ComboBox cmbStatus;

        private Panel pnlContent;

#pragma warning disable CS8618
        public EditEmployeeDetailsForm(Employee employee)
#pragma warning restore CS8618
        {
            selectedEmployee = employee;

            SetupUI();
            LoadPositions();
            LoadEmployeeDetails();
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Edit Employee";
            Size = new Size(470, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BlushCanvas;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel header = AppTheme.CreateTopBanner("Edit Employee Profile", compact: true);

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.PowderWhite,
                AutoScrollMinSize = new Size(0, 910)
            };

            Controls.Add(pnlContent);
            Controls.Add(header);

            Label lblTitle = new Label
            {
                Text = "Update Employee Details",
                Font = AppTheme.HeadingFont(15f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(30, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlContent.Controls.Add(lblTitle);

            // Employee ID (READ ONLY)
            AddLabel("Employee ID (Cannot be changed)", 30, 62);

            TextBox txtEmployeeId = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 86), 380);
            txtEmployeeId.ReadOnly = true;
            txtEmployeeId.Text = selectedEmployee.EmployeeId.ToString();

            AddLabel("First Name", 30, 132);
            txtFirstName = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 156), 380);

            AddLabel("Middle Name (Optional)", 30, 202);
            txtMiddleName = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 226), 380);

            AddLabel("Last Name", 30, 272);
            txtLastName = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 296), 380);

            AddLabel("Name Extension", 30, 342);

            cmbExtension = new ComboBox
            {
                Location = new Point(30, 366),
                Width = 380,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.InputFont()
            };

            cmbExtension.Items.AddRange(new object[]
            {
                "None", "Jr.", "Sr.", "II", "III", "IV", "Other"
            });

            cmbExtension.SelectedIndex = 0;
            cmbExtension.SelectedIndexChanged +=
                CmbExtension_SelectedIndexChanged;
            pnlContent.Controls.Add(cmbExtension);

            AddLabel("Enter Other Extension", 30, 404);
            txtOtherExtension = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 428), 380);
            txtOtherExtension.Visible = false;
            txtOtherExtension.Enabled = false;
            if (txtOtherExtension.Parent != null)
            {
                txtOtherExtension.Parent.Visible = false;
            }

            // Position Dropdown
            AddLabel("Position", 30, 474);

            cmbPosition = new ComboBox
            {
                Location = new Point(30, 498),
                Width = 380,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.InputFont(),
                FormattingEnabled = true
            };

            cmbPosition.Format += (s, e) =>
            {
                if (e.ListItem is Position pos)
                {
                    e.Value = pos.PositionName + " (₱" + pos.DailyRate.ToString("N2") + "/day)";
                }
            };
            pnlContent.Controls.Add(cmbPosition);

            AddLabel("Contact Information", 30, 536);
            txtContactInfo = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 560), 380);

            AddLabel("Employment Status", 30, 606);

            cmbStatus = new ComboBox
            {
                Location = new Point(30, 630),
                Width = 380,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.InputFont()
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Regular",
                "Probationary",
                "Contractual",
                "Part-Time"
            });
            pnlContent.Controls.Add(cmbStatus);

            AddLabel("Username", 30, 668);
            txtUsername = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 692), 380);

            AddLabel("New Password (Leave blank to keep current password)", 30, 738);
            txtPassword = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 762), 380, isPassword: true);

            Button btnUpdate = new Button
            {
                Text = "UPDATE EMPLOYEE",
                Location = new Point(30, 818),
                Size = new Size(184, 42)
            };
            AppTheme.StylePrimaryButton(btnUpdate);
            btnUpdate.Click += BtnUpdate_Click;

            Button btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(226, 818),
                Size = new Size(184, 42)
            };
            AppTheme.StyleSecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => Close();

            pnlContent.Controls.Add(btnUpdate);
            pnlContent.Controls.Add(btnCancel);
        }

        private void LoadPositions()
        {
            try
            {
                cmbPosition.Items.Clear();
                List<Position> positions = PositionManager.GetAllPositions();

                foreach (Position pos in positions)
                {
                    cmbPosition.Items.Add(pos);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load positions from the database: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadEmployeeDetails()
        {
            txtFirstName.Text = selectedEmployee.FirstName;
            txtMiddleName.Text = selectedEmployee.MiddleName;
            txtLastName.Text = selectedEmployee.LastName;

            for (int i = 0; i < cmbPosition.Items.Count; i++)
            {
                if (cmbPosition.Items[i] is Position pos &&
                    pos.PositionId == selectedEmployee.PositionId)
                {
                    cmbPosition.SelectedIndex = i;
                    break;
                }
            }

            if (cmbPosition.SelectedIndex == -1 && cmbPosition.Items.Count > 0)
            {
                cmbPosition.SelectedIndex = 0;
            }

            txtContactInfo.Text = selectedEmployee.ContactInfo;
            txtUsername.Text = selectedEmployee.Username;

            cmbStatus.SelectedItem =
                selectedEmployee.EmploymentStatus;

            string extension = selectedEmployee.NameExtension;

            if (string.IsNullOrWhiteSpace(extension))
            {
                cmbExtension.SelectedItem = "None";
            }
            else if (cmbExtension.Items.Contains(extension))
            {
                cmbExtension.SelectedItem = extension;
            }
            else
            {
                cmbExtension.SelectedItem = "Other";
                txtOtherExtension.Text = extension;
            }
        }

        private void CmbExtension_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            bool isOther =
                cmbExtension.SelectedItem?.ToString() == "Other";

            txtOtherExtension.Visible = isOther;
            txtOtherExtension.Enabled = isOther;
            if (txtOtherExtension.Parent != null)
            {
                txtOtherExtension.Parent.Visible = isOther;
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                !(cmbPosition.SelectedItem is Position selectedPosition) ||
                string.IsNullOrWhiteSpace(txtContactInfo.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbExtension.SelectedItem?.ToString() == "Other" &&
                string.IsNullOrWhiteSpace(txtOtherExtension.Text))
            {
                MessageBox.Show(
                    "Please enter the custom name extension.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Employee updatedEmployee = new Employee
            {
                EmployeeId = selectedEmployee.EmployeeId,
                UserId = selectedEmployee.UserId,
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                LastName = txtLastName.Text.Trim()
            };

            if (cmbExtension.SelectedItem?.ToString() == "Other")
            {
                updatedEmployee.NameExtension =
                    txtOtherExtension.Text.Trim();
            }
            else if (cmbExtension.SelectedItem?.ToString() == "None")
            {
                updatedEmployee.NameExtension = "";
            }
            else
            {
                updatedEmployee.NameExtension =
                    cmbExtension.SelectedItem?.ToString() ?? "";
            }

            updatedEmployee.PositionId = selectedPosition.PositionId;
            updatedEmployee.ContactInfo = txtContactInfo.Text.Trim();
            updatedEmployee.EmploymentStatus = cmbStatus.Text;
            updatedEmployee.Username = txtUsername.Text.Trim();
            updatedEmployee.PasswordHash = txtPassword.Text;

            try
            {
                bool result =
                    EmployeeManager.UpdateEmployee(updatedEmployee);

                if (result)
                {
                    MessageBox.Show(
                        "Employee information successfully updated!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Employee not found or username already exists. " +
                        "Please check your information.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error while updating employee: " + ex.Message,
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = AppTheme.LabelFont(9f, bold: true),
                ForeColor = AppTheme.MidnightBurgundy,
                BackColor = Color.Transparent
            };

            pnlContent.Controls.Add(label);
        }
    }
}