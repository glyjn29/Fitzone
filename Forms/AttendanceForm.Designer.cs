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
            SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            lblInfo.ForeColor = Color.FromArgb(244, 244, 248);
            lblInfo.Name = "lblInfo";
            lblInfo.AutoSize = true;
            lblInfo.Text = "Member name  -  Program name";
            lblInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfo.Location = new Point(20, 18);
            lblInfo.TabIndex = 0;
            dgvAttendance.Location = new Point(20, 52);
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.RowHeadersWidth = 62;
            dgvAttendance.Size = new Size(660, 220);
            dgvAttendance.TabIndex = 1;
            lblSummary.ForeColor = Color.FromArgb(46, 204, 113);
            lblSummary.Name = "lblSummary";
            lblSummary.AutoSize = true;
            lblSummary.Text = "Present: 0     Absent: 0";
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummary.Location = new Point(20, 284);
            lblSummary.TabIndex = 2;
            lblDate.ForeColor = Color.FromArgb(244, 244, 248);
            lblDate.Name = "lblDate";
            lblDate.AutoSize = true;
            lblDate.Text = "Session date";
            lblDate.Font = new Font("Segoe UI", 9.5F);
            lblDate.Location = new Point(20, 322);
            lblDate.TabIndex = 3;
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
            lblStatus.ForeColor = Color.FromArgb(244, 244, 248);
            lblStatus.Name = "lblStatus";
            lblStatus.AutoSize = true;
            lblStatus.Text = "Status";
            lblStatus.Font = new Font("Segoe UI", 9.5F);
            lblStatus.Location = new Point(180, 322);
            lblStatus.TabIndex = 5;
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
            lblNotes.ForeColor = Color.FromArgb(244, 244, 248);
            lblNotes.Name = "lblNotes";
            lblNotes.AutoSize = true;
            lblNotes.Text = "Notes (optional)";
            lblNotes.Font = new Font("Segoe UI", 9.5F);
            lblNotes.Location = new Point(320, 322);
            lblNotes.TabIndex = 7;
            txtNotes.BackColor = Color.FromArgb(46, 47, 60);
            txtNotes.ForeColor = Color.FromArgb(244, 244, 248);
            txtNotes.Name = "txtNotes";
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Segoe UI", 9.5F);
            txtNotes.Size = new Size(360, 25);
            txtNotes.Location = new Point(320, 348);
            txtNotes.TabIndex = 8;
            btnRecord.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnRecord.Name = "btnRecord";
            btnRecord.Text = "Record";
            btnRecord.Size = new Size(110, 34);
            btnRecord.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRecord.Margin = new Padding(0, 0, 8, 0);
            btnRecord.Location = new Point(20, 406);
            btnRecord.TabIndex = 9;
            btnRecord.Click += new System.EventHandler(btnRecord_Click);
            btnRemove.Kind = FitZoneGym.Controls.ButtonKind.Danger;
            btnRemove.Name = "btnRemove";
            btnRemove.Text = "Remove";
            btnRemove.Size = new Size(110, 34);
            btnRemove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemove.Margin = new Padding(0, 0, 8, 0);
            btnRemove.Location = new Point(140, 406);
            btnRemove.TabIndex = 10;
            btnRemove.Click += new System.EventHandler(btnRemove_Click);
            btnClose.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnClose.Name = "btnClose";
            btnClose.Text = "Close";
            btnClose.Size = new Size(110, 34);
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Location = new Point(570, 406);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.TabIndex = 11;
            BackColor = Color.FromArgb(24, 25, 33);
            ForeColor = Color.FromArgb(244, 244, 248);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(700, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Attendance";
            CancelButton = btnClose;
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
