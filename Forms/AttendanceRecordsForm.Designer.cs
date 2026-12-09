namespace tagUMpay
{
    partial class AttendanceRecordsForm
    {
        private System.ComponentModel.IContainer components = null;

        // Filter bar (top)
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;

        // Records grid (center)
        private System.Windows.Forms.DataGridView dgvAttendance;

        // Summary bar
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblDaysWorked;
        private System.Windows.Forms.Label lblDaysAbsent;

        // Record attendance box (bottom, admin only)
        private System.Windows.Forms.GroupBox grpRecord;
        private System.Windows.Forms.Label lblRecEmployee;
        private System.Windows.Forms.ComboBox cmbRecEmployee;
        private System.Windows.Forms.Label lblRecDate;
        private System.Windows.Forms.DateTimePicker dtpRecDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlFilter = new Panel();
            lblEmployee = new Label();
            cmbEmployee = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            dgvAttendance = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            pnlSummary = new Panel();
            lblDaysWorked = new Label();
            lblDaysAbsent = new Label();
            grpRecord = new GroupBox();
            lblRecEmployee = new Label();
            cmbRecEmployee = new ComboBox();
            lblRecDate = new Label();
            dtpRecDate = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblTime = new Label();
            dtpTime = new DateTimePicker();
            btnSave = new Button();
            btnClear = new Button();
            pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            pnlSummary.SuspendLayout();
            grpRecord.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(lblEmployee);
            pnlFilter.Controls.Add(cmbEmployee);
            pnlFilter.Controls.Add(lblFrom);
            pnlFilter.Controls.Add(dtpFrom);
            pnlFilter.Controls.Add(lblTo);
            pnlFilter.Controls.Add(dtpTo);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Margin = new Padding(4);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12);
            pnlFilter.Size = new Size(975, 88);
            pnlFilter.TabIndex = 3;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(19, 15);
            lblEmployee.Margin = new Padding(4, 0, 4, 0);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(90, 25);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "Employee";
            // 
            // cmbEmployee
            // 
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.Location = new Point(19, 41);
            cmbEmployee.Margin = new Padding(4);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(249, 33);
            cmbEmployee.TabIndex = 1;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(288, 15);
            lblFrom.Margin = new Padding(4, 0, 4, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(54, 25);
            lblFrom.TabIndex = 2;
            lblFrom.Text = "From";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(288, 41);
            dtpFrom.Margin = new Padding(4);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(162, 31);
            dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(469, 15);
            lblTo.Margin = new Padding(4, 0, 4, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(30, 25);
            lblTo.TabIndex = 4;
            lblTo.Text = "To";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(469, 41);
            dtpTo.Margin = new Padding(4);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(162, 31);
            dtpTo.TabIndex = 5;
            // 
            // dgvAttendance
            // 
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToDeleteRows = false;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendance.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6 });
            dgvAttendance.Dock = DockStyle.Fill;
            dgvAttendance.Location = new Point(0, 88);
            dgvAttendance.Margin = new Padding(4);
            dgvAttendance.MultiSelect = false;
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.RowHeadersVisible = false;
            dgvAttendance.RowHeadersWidth = 62;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.Size = new Size(975, 387);
            dgvAttendance.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Date";
            dataGridViewTextBoxColumn1.MinimumWidth = 8;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Employee";
            dataGridViewTextBoxColumn2.MinimumWidth = 8;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Time In";
            dataGridViewTextBoxColumn3.MinimumWidth = 8;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Time Out";
            dataGridViewTextBoxColumn4.MinimumWidth = 8;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Overtime Hrs";
            dataGridViewTextBoxColumn5.MinimumWidth = 8;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Status";
            dataGridViewTextBoxColumn6.MinimumWidth = 8;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // pnlSummary
            // 
            pnlSummary.Controls.Add(lblDaysWorked);
            pnlSummary.Controls.Add(lblDaysAbsent);
            pnlSummary.Dock = DockStyle.Bottom;
            pnlSummary.Location = new Point(0, 475);
            pnlSummary.Margin = new Padding(4);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(975, 50);
            pnlSummary.TabIndex = 1;
            // 
            // lblDaysWorked
            // 
            lblDaysWorked.AutoSize = true;
            lblDaysWorked.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDaysWorked.Location = new Point(19, 12);
            lblDaysWorked.Margin = new Padding(4, 0, 4, 0);
            lblDaysWorked.Name = "lblDaysWorked";
            lblDaysWorked.Size = new Size(160, 28);
            lblDaysWorked.TabIndex = 0;
            lblDaysWorked.Text = "Days Worked: 0";
            // 
            // lblDaysAbsent
            // 
            lblDaysAbsent.AutoSize = true;
            lblDaysAbsent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDaysAbsent.Location = new Point(360, 12);
            lblDaysAbsent.Margin = new Padding(4, 0, 4, 0);
            lblDaysAbsent.Name = "lblDaysAbsent";
            lblDaysAbsent.Size = new Size(176, 28);
            lblDaysAbsent.TabIndex = 1;
            lblDaysAbsent.Text = "Total Absences: 0";
            // 
            // grpRecord
            // 
            grpRecord.Controls.Add(lblRecEmployee);
            grpRecord.Controls.Add(cmbRecEmployee);
            grpRecord.Controls.Add(lblRecDate);
            grpRecord.Controls.Add(dtpRecDate);
            grpRecord.Controls.Add(lblStatus);
            grpRecord.Controls.Add(cmbStatus);
            grpRecord.Controls.Add(lblTime);
            grpRecord.Controls.Add(dtpTime);
            grpRecord.Controls.Add(btnSave);
            grpRecord.Controls.Add(btnClear);
            grpRecord.Dock = DockStyle.Bottom;
            grpRecord.Location = new Point(0, 470);
            grpRecord.Margin = new Padding(4);
            grpRecord.Name = "grpRecord";
            grpRecord.Padding = new Padding(4);
            grpRecord.Size = new Size(975, 180);
            grpRecord.TabIndex = 2;
            grpRecord.TabStop = false;
            grpRecord.Text = "Record Attendance";
            // 
            // lblRecEmployee
            // 
            lblRecEmployee.AutoSize = true;
            lblRecEmployee.Location = new Point(19, 35);
            lblRecEmployee.Margin = new Padding(4, 0, 4, 0);
            lblRecEmployee.Name = "lblRecEmployee";
            lblRecEmployee.Size = new Size(90, 25);
            lblRecEmployee.TabIndex = 0;
            lblRecEmployee.Text = "Employee";
            // 
            // cmbRecEmployee
            // 
            cmbRecEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecEmployee.Location = new Point(19, 62);
            cmbRecEmployee.Margin = new Padding(4);
            cmbRecEmployee.Name = "cmbRecEmployee";
            cmbRecEmployee.Size = new Size(249, 33);
            cmbRecEmployee.TabIndex = 1;
            // 
            // lblRecDate
            // 
            lblRecDate.AutoSize = true;
            lblRecDate.Location = new Point(288, 35);
            lblRecDate.Margin = new Padding(4, 0, 4, 0);
            lblRecDate.Name = "lblRecDate";
            lblRecDate.Size = new Size(49, 25);
            lblRecDate.TabIndex = 2;
            lblRecDate.Text = "Date";
            // 
            // dtpRecDate
            // 
            dtpRecDate.Format = DateTimePickerFormat.Short;
            dtpRecDate.Location = new Point(288, 62);
            dtpRecDate.Margin = new Padding(4);
            dtpRecDate.Name = "dtpRecDate";
            dtpRecDate.Size = new Size(162, 31);
            dtpRecDate.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(469, 35);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Attendance Action";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Present", "Absent" });
            cmbStatus.Location = new Point(469, 62);
            cmbStatus.Margin = new Padding(4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(149, 33);
            cmbStatus.TabIndex = 5;
            //
            // TIME
            //
            lblTime.AutoSize = true;
            lblTime.Location = new Point(19, 110);
            lblTime.Name = "lblTime";
            lblTime.Text = "Time In";

            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "hh:mm tt";
            dtpTime.ShowUpDown = true;
            dtpTime.Location = new Point(19, 135);
            dtpTime.Name = "dtpTime";
            dtpTime.Size = new Size(150, 31);
            // 
            // btnSave
            // 
            btnSave.Location = new Point(656, 125);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(125, 40);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(794, 125);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 40);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // AttendanceRecordsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(975, 650);
            Controls.Add(dgvAttendance);
            Controls.Add(pnlSummary);
            Controls.Add(grpRecord);
            Controls.Add(pnlFilter);
            Margin = new Padding(4);
            MinimumSize = new Size(994, 611);
            Name = "AttendanceRecordsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "tagUMpay - Attendance Records";
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            grpRecord.ResumeLayout(false);
            grpRecord.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}
