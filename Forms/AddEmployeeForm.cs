using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace tagUMpay
{
    public class AddEmployeeForm : Form
    {
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtLastName;
        private TextBox txtOtherExtension;
        private ComboBox cmbExtension;
        private ComboBox cmbPosition;
        private TextBox txtContactInfo;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbStatus;

        private Button btnSave;
        private Button btnCancel;

        private Panel pnlContent;

#pragma warning disable CS8618
        public AddEmployeeForm()
#pragma warning restore CS8618
        {
            SetupUI();
            LoadPositions();
        }

        private void CmbExtension_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isOther = cmbExtension.SelectedItem?.ToString() == "Other";

            txtOtherExtension.Visible = isOther;
            txtOtherExtension.Enabled = isOther;
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Add Employee";
            Size = new Size(450, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                AutoScrollMinSize = new Size(0, 820)
            };

            Controls.Add(pnlContent);

            // Form Title
            Label lblTitle = new Label
            {
                Text = "Add New Employee",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(122, 28, 28),
                Location = new Point(30, 20),
                AutoSize = true
            };

            pnlContent.Controls.Add(lblTitle);

            // Required Fields Instruction
            Label lblInstruction = new Label
            {
                Text = "* All fields marked with an asterisk (*) must be filled out.",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(122, 28, 28),
                Location = new Point(30, 55),
                AutoSize = true
            };

            pnlContent.Controls.Add(lblInstruction);

            // First Name
            AddRequiredLabel("First Name", 30, 90);
            txtFirstName = AddTextBox(30, 115);

            // Middle Name
            AddLabel("Middle Name (Optional)", 30, 155);
            txtMiddleName = AddTextBox(30, 180);

            // Last Name
            AddRequiredLabel("Last Name", 30, 220);
            txtLastName = AddTextBox(30, 245);

            // Name Extension
            AddLabel("Name Extension (Optional)", 30, 285);

            cmbExtension = new ComboBox
            {
                Location = new Point(30, 310),
                Width = 360,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbExtension.Items.AddRange(new object[]
            {
                "None", "Jr.", "Sr.", "II", "III", "IV", "Other"
            });

            cmbExtension.SelectedIndex = 0;
            cmbExtension.SelectedIndexChanged += CmbExtension_SelectedIndexChanged;

            pnlContent.Controls.Add(cmbExtension);

            // Custom Extension
            AddRequiredLabel("Enter Other Extension", 30, 345);

            txtOtherExtension = AddTextBox(30, 370);
            txtOtherExtension.Visible = false;
            txtOtherExtension.Enabled = false;

            // Position Dropdown
            AddRequiredLabel("Position", 30, 410);

            cmbPosition = new ComboBox
            {
                Location = new Point(30, 435),
                Width = 360,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10),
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

            // Contact Information
            AddRequiredLabel("Contact Information", 30, 475);
            txtContactInfo = AddTextBox(30, 500);

            // Employment Status
            AddRequiredLabel("Employment Status", 30, 540);

            cmbStatus = new ComboBox
            {
                Location = new Point(30, 565),
                Width = 360,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Regular",
                "Probationary",
                "Contractual",
                "Part-Time"
            });

            cmbStatus.SelectedIndex = 0;

            pnlContent.Controls.Add(cmbStatus);

            // Username
            AddRequiredLabel("Username", 30, 605);
            txtUsername = AddTextBox(30, 630);

            // Password with embedded Eye toggle button
            AddRequiredLabel("Password", 30, 670);
            txtPassword = PasswordEyeHelper.CreatePasswordBoxWithEye(
                pnlContent,
                new Point(30, 695),
                360,
                new Font("Segoe UI", 10)
            );

            // Save Button
            btnSave = new Button
            {
                Text = "SAVE EMPLOYEE",
                Location = new Point(30, 740),
                Size = new Size(175, 40),
                BackColor = Color.FromArgb(122, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            // Cancel Button
            btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(215, 740),
                Size = new Size(175, 40),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => Close();

            pnlContent.Controls.Add(btnSave);
            pnlContent.Controls.Add(btnCancel);
            pnlContent.AutoScrollMinSize = new Size(0, 795);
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

                if (cmbPosition.Items.Count > 0)
                {
                    cmbPosition.SelectedIndex = 0;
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

        // Creates a regular label for optional fields
        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            pnlContent.Controls.Add(label);
        }

        // Creates a label with a red asterisk
        private void AddRequiredLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            Label lblAsterisk = new Label
            {
                Text = "*",
                Location = new Point(
                    x + TextRenderer.MeasureText(text, lbl.Font).Width,
                    y
                ),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Red
            };

            pnlContent.Controls.Add(lbl);
            pnlContent.Controls.Add(lblAsterisk);
        }

        // Creates a textbox
        private TextBox AddTextBox(int x, int y)
        {
            TextBox textBox = new TextBox
            {
                Location = new Point(x, y),
                Width = 360,
                Font = new Font("Segoe UI", 10)
            };

            pnlContent.Controls.Add(textBox);

            return textBox;
        }

        // SAVE EMPLOYEE
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                !(cmbPosition.SelectedItem is Position selectedPosition) ||
                string.IsNullOrWhiteSpace(txtContactInfo.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Check custom name extension
            if (cmbExtension.SelectedItem?.ToString() == "Other" &&
                string.IsNullOrWhiteSpace(txtOtherExtension.Text))
            {
                MessageBox.Show(
                    "Please enter the custom name extension.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtOtherExtension.Focus();
                return;
            }

            // Create new employee
            Employee newEmployee = new Employee
            {
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                LastName = txtLastName.Text.Trim()
            };

            if (cmbExtension.SelectedItem?.ToString() == "Other")
            {
                newEmployee.NameExtension = txtOtherExtension.Text.Trim();
            }
            else if (cmbExtension.SelectedItem?.ToString() == "None")
            {
                newEmployee.NameExtension = "";
            }
            else
            {
                newEmployee.NameExtension =
                    cmbExtension.SelectedItem?.ToString() ?? "";
            }

            newEmployee.PositionId = selectedPosition.PositionId;
            newEmployee.ContactInfo = txtContactInfo.Text.Trim();
            newEmployee.EmploymentStatus = cmbStatus.Text;
            newEmployee.Username = txtUsername.Text.Trim();
            newEmployee.PasswordHash = txtPassword.Text;

            try
            {
                bool result = EmployeeManager.AddEmployee(newEmployee);

                if (result)
                {
                    MessageBox.Show(
                        "Employee successfully added!\nEmployee ID: " +
                        newEmployee.EmployeeId,
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Username already exists. Please use another username.",
                        "Duplicate Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error while saving employee: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}