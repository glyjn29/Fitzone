namespace FitZoneGym.Forms
{
    partial class AttendanceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblInfo = new Label();
            dgvAttendance = new FitZoneGym.Controls.ThemedGrid();
            lblSummary = new Label();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnRecord = new FitZoneGym.Controls.ThemedButton();
            btnRemove = new FitZoneGym.Controls.ThemedButton();
            btnClose = new FitZoneGym.Controls.ThemedButton();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            SuspendLayout();
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfo.ForeColor = Color.FromArgb(244, 244, 248);
            lblInfo.Location = new Point(20, 18);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(351, 30);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Member name  -  Program name";
            // 
            // dgvAttendance
            // 
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToDeleteRows = false;
            dgvAttendance.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.BackgroundColor = Color.FromArgb(35, 36, 47);
            dgvAttendance.BorderStyle = BorderStyle.None;
            dgvAttendance.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAttendance.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAttendance.ColumnHeadersHeight = 38;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(244, 244, 248);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAttendance.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAttendance.EnableHeadersVisualStyles = false;
            dgvAttendance.Font = new Font("Segoe UI", 9.5F);
            dgvAttendance.GridColor = Color.FromArgb(48, 50, 64);
            dgvAttendance.Location = new Point(20, 52);
            dgvAttendance.MultiSelect = false;
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.RowHeadersVisible = false;
            dgvAttendance.RowHeadersWidth = 62;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.Size = new Size(660, 220);
            dgvAttendance.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(46, 204, 113);
            lblSummary.Location = new Point(20, 284);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(225, 28);
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Present: 0     Absent: 0";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9.5F);
            lblDate.ForeColor = Color.FromArgb(244, 244, 248);
            lblDate.Location = new Point(20, 322);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(117, 25);
            lblDate.TabIndex = 3;
            lblDate.Text = "Session date";
            // 
            // dtpDate
            // 
            dtpDate.CalendarForeColor = Color.FromArgb(244, 244, 248);
            dtpDate.CalendarMonthBackground = Color.FromArgb(46, 47, 60);
            dtpDate.CalendarTitleBackColor = Color.FromArgb(255, 106, 0);
            dtpDate.CalendarTitleForeColor = Color.White;
            dtpDate.CalendarTrailingForeColor = Color.FromArgb(152, 155, 172);
            dtpDate.Font = new Font("Segoe UI", 9.5F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(20, 346);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 33);
            dtpDate.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F);
            lblStatus.ForeColor = Color.FromArgb(244, 244, 248);
            lblStatus.Location = new Point(180, 318);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(62, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.BackColor = Color.FromArgb(46, 47, 60);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FlatStyle = FlatStyle.Flat;
            cboStatus.Font = new Font("Segoe UI", 9.5F);
            cboStatus.ForeColor = Color.FromArgb(244, 244, 248);
            cboStatus.Items.AddRange(new object[] { "Present", "Absent" });
            cboStatus.Location = new Point(180, 346);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(120, 33);
            cboStatus.TabIndex = 6;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 9.5F);
            lblNotes.ForeColor = Color.FromArgb(244, 244, 248);
            lblNotes.Location = new Point(320, 322);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(148, 25);
            lblNotes.TabIndex = 7;
            lblNotes.Text = "Notes (optional)";
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.FromArgb(46, 47, 60);
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Segoe UI", 9.5F);
            txtNotes.ForeColor = Color.FromArgb(244, 244, 248);
            txtNotes.Location = new Point(320, 348);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(360, 33);
            txtNotes.TabIndex = 8;
            // 
            // btnRecord
            // 
            btnRecord.BackColor = Color.FromArgb(255, 106, 0);
            btnRecord.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnRecord.FlatAppearance.BorderSize = 0;
            btnRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnRecord.FlatStyle = FlatStyle.Flat;
            btnRecord.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRecord.ForeColor = Color.White;
            btnRecord.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnRecord.Location = new Point(20, 406);
            btnRecord.Margin = new Padding(0, 0, 8, 0);
            btnRecord.Name = "btnRecord";
            btnRecord.Size = new Size(110, 34);
            btnRecord.TabIndex = 9;
            btnRecord.Text = "Record";
            btnRecord.UseVisualStyleBackColor = false;
            btnRecord.Click += btnRecord_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(239, 68, 68);
            btnRemove.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 68, 68);
            btnRemove.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 113, 113);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.Kind = FitZoneGym.Controls.ButtonKind.Danger;
            btnRemove.Location = new Point(140, 406);
            btnRemove.Margin = new Padding(0, 0, 8, 0);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(110, 34);
            btnRemove.TabIndex = 10;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(46, 47, 60);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(244, 244, 248);
            btnClose.Location = new Point(570, 406);
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 34);
            btnClose.TabIndex = 11;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // AttendanceForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(24, 25, 33);
            CancelButton = btnClose;
            ClientSize = new Size(700, 460);
            Controls.Add(lblInfo);
            Controls.Add(dgvAttendance);
            Controls.Add(lblSummary);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnRecord);
            Controls.Add(btnRemove);
            Controls.Add(btnClose);
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(244, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AttendanceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Attendance";
            Load += AttendanceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private FitZoneGym.Controls.ThemedGrid dgvAttendance;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private FitZoneGym.Controls.ThemedButton btnRecord;
        private FitZoneGym.Controls.ThemedButton btnRemove;
        private FitZoneGym.Controls.ThemedButton btnClose;
    }
}
