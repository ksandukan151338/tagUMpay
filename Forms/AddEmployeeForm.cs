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
            if (txtOtherExtension.Parent != null)
            {
                txtOtherExtension.Parent.Visible = isOther;
            }
        }

        private void SetupUI()
        {
            Text = "tagUMpay - Add Employee";
            Size = new Size(470, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BlushCanvas;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel header = AppTheme.CreateTopBanner("Add Employee Record", compact: true);

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.PowderWhite,
                AutoScrollMinSize = new Size(0, 840)
            };

            Controls.Add(pnlContent);
            Controls.Add(header);

            // Form Title
            Label lblTitle = new Label
            {
                Text = "Add New Employee",
                Font = AppTheme.HeadingFont(15f),
                ForeColor = AppTheme.MidnightBurgundy,
                Location = new Point(30, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlContent.Controls.Add(lblTitle);

            // Required Fields Instruction
            Label lblInstruction = new Label
            {
                Text = "* All fields marked with an asterisk (*) must be filled out.",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = AppTheme.MutedText,
                Location = new Point(30, 50),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlContent.Controls.Add(lblInstruction);

            // First Name
            AddRequiredLabel("First Name", 30, 84);
            txtFirstName = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 108), 380);

            // Middle Name
            AddLabel("Middle Name (Optional)", 30, 152);
            txtMiddleName = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 176), 380);

            // Last Name
            AddRequiredLabel("Last Name", 30, 220);
            txtLastName = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 244), 380);

            // Name Extension
            AddLabel("Name Extension (Optional)", 30, 288);

            cmbExtension = new ComboBox
            {
                Location = new Point(30, 312),
                Width = 380,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.InputFont()
            };

            cmbExtension.Items.AddRange(new object[]
            {
                "None", "Jr.", "Sr.", "II", "III", "IV", "Other"
            });

            cmbExtension.SelectedIndex = 0;
            cmbExtension.SelectedIndexChanged += CmbExtension_SelectedIndexChanged;
            pnlContent.Controls.Add(cmbExtension);

            // Custom Extension
            AddRequiredLabel("Enter Other Extension", 30, 348);

            txtOtherExtension = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 372), 380);
            txtOtherExtension.Visible = false;
            txtOtherExtension.Enabled = false;
            if (txtOtherExtension.Parent != null)
            {
                txtOtherExtension.Parent.Visible = false;
            }

            // Position Dropdown
            AddRequiredLabel("Position", 30, 416);

            cmbPosition = new ComboBox
            {
                Location = new Point(30, 440),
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

            // Contact Information
            AddRequiredLabel("Contact Information", 30, 478);
            txtContactInfo = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 502), 380);

            // Employment Status
            AddRequiredLabel("Employment Status", 30, 546);

            cmbStatus = new ComboBox
            {
                Location = new Point(30, 570),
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

            cmbStatus.SelectedIndex = 0;
            pnlContent.Controls.Add(cmbStatus);

            // Username
            AddRequiredLabel("Username", 30, 608);
            txtUsername = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 632), 380);

            // Password with embedded Eye toggle button
            AddRequiredLabel("Password", 30, 676);
            txtPassword = AppTheme.CreateRoundedInputBox(pnlContent, new Point(30, 700), 380, isPassword: true);

            // Save Button
            btnSave = new Button
            {
                Text = "SAVE EMPLOYEE",
                Location = new Point(30, 754),
                Size = new Size(184, 42)
            };
            AppTheme.StylePrimaryButton(btnSave);
            btnSave.Click += BtnSave_Click;

            // Cancel Button
            btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(226, 754),
                Size = new Size(184, 42)
            };
            AppTheme.StyleSecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => Close();

            pnlContent.Controls.Add(btnSave);
            pnlContent.Controls.Add(btnCancel);
            pnlContent.AutoScrollMinSize = new Size(0, 820);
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

        private void AddRequiredLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = AppTheme.LabelFont(9f, bold: true),
                ForeColor = AppTheme.MidnightBurgundy,
                BackColor = Color.Transparent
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
                ForeColor = Color.Firebrick,
                BackColor = Color.Transparent
            };

            pnlContent.Controls.Add(lbl);
            pnlContent.Controls.Add(lblAsterisk);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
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