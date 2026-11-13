namespace FitZoneGym.Forms
{
    partial class ScheduleEditForm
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
            lblProgram = new Label();
            cboProgram = new ComboBox();
            lblCoach = new Label();
            cboCoach = new ComboBox();
            lblDay = new Label();
            cboDay = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblSlots = new Label();
            numSlots = new NumericUpDown();
            btnSave = new FitZoneGym.Controls.ThemedButton();
            btnCancel = new FitZoneGym.Controls.ThemedButton();
            SuspendLayout();
            lblProgram.ForeColor = Color.FromArgb(244, 244, 248);
            lblProgram.Name = "lblProgram";
            lblProgram.AutoSize = true;
            lblProgram.Text = "Program *";
            lblProgram.Font = new Font("Segoe UI", 9.5F);
            lblProgram.Location = new Point(20, 22);
            lblProgram.TabIndex = 0;
            cboProgram.BackColor = Color.FromArgb(46, 47, 60);
            cboProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProgram.FlatStyle = FlatStyle.Flat;
            cboProgram.Font = new Font("Segoe UI", 9.5F);
            cboProgram.ForeColor = Color.FromArgb(244, 244, 248);
            cboProgram.Location = new Point(160, 18);
            cboProgram.Name = "cboProgram";
            cboProgram.Size = new Size(320, 33);
            cboProgram.TabIndex = 1;
            lblCoach.ForeColor = Color.FromArgb(244, 244, 248);
            lblCoach.Name = "lblCoach";
            lblCoach.AutoSize = true;
            lblCoach.Text = "Coach *";
            lblCoach.Font = new Font("Segoe UI", 9.5F);
            lblCoach.Location = new Point(20, 62);
            lblCoach.TabIndex = 2;
            cboCoach.BackColor = Color.FromArgb(46, 47, 60);
            cboCoach.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCoach.FlatStyle = FlatStyle.Flat;
            cboCoach.Font = new Font("Segoe UI", 9.5F);
            cboCoach.ForeColor = Color.FromArgb(244, 244, 248);
            cboCoach.Location = new Point(160, 58);
            cboCoach.Name = "cboCoach";
            cboCoach.Size = new Size(320, 33);
            cboCoach.TabIndex = 3;
            lblDay.ForeColor = Color.FromArgb(244, 244, 248);
            lblDay.Name = "lblDay";
            lblDay.AutoSize = true;
            lblDay.Text = "Day *";
            lblDay.Font = new Font("Segoe UI", 9.5F);
            lblDay.Location = new Point(20, 102);
            lblDay.TabIndex = 4;
            cboDay.BackColor = Color.FromArgb(46, 47, 60);
            cboDay.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDay.FlatStyle = FlatStyle.Flat;
            cboDay.Font = new Font("Segoe UI", 9.5F);
            cboDay.ForeColor = Color.FromArgb(244, 244, 248);
            cboDay.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            cboDay.Location = new Point(160, 98);
            cboDay.Name = "cboDay";
            cboDay.Size = new Size(160, 33);
            cboDay.TabIndex = 5;
            lblStart.ForeColor = Color.FromArgb(244, 244, 248);
            lblStart.Name = "lblStart";
            lblStart.AutoSize = true;
            lblStart.Text = "Start time *";
            lblStart.Font = new Font("Segoe UI", 9.5F);
            lblStart.Location = new Point(20, 142);
            lblStart.TabIndex = 6;
            dtpStart.CalendarForeColor = Color.FromArgb(244, 244, 248);
            dtpStart.CalendarMonthBackground = Color.FromArgb(46, 47, 60);
            dtpStart.CalendarTitleBackColor = Color.FromArgb(255, 106, 0);
            dtpStart.CalendarTitleForeColor = Color.White;
            dtpStart.CalendarTrailingForeColor = Color.FromArgb(152, 155, 172);
            dtpStart.Font = new Font("Segoe UI", 9.5F);
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.CustomFormat = "HH:mm";
            dtpStart.ShowUpDown = true;
            dtpStart.Location = new Point(160, 138);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(100, 33);
            dtpStart.TabIndex = 7;
            lblEnd.ForeColor = Color.FromArgb(244, 244, 248);
            lblEnd.Name = "lblEnd";
            lblEnd.AutoSize = true;
            lblEnd.Text = "End time *";
            lblEnd.Font = new Font("Segoe UI", 9.5F);
            lblEnd.Location = new Point(20, 182);
            lblEnd.TabIndex = 8;
            dtpEnd.CalendarForeColor = Color.FromArgb(244, 244, 248);
            dtpEnd.CalendarMonthBackground = Color.FromArgb(46, 47, 60);
            dtpEnd.CalendarTitleBackColor = Color.FromArgb(255, 106, 0);
            dtpEnd.CalendarTitleForeColor = Color.White;
            dtpEnd.CalendarTrailingForeColor = Color.FromArgb(152, 155, 172);
            dtpEnd.Font = new Font("Segoe UI", 9.5F);
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.CustomFormat = "HH:mm";
            dtpEnd.ShowUpDown = true;
            dtpEnd.Location = new Point(160, 178);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(100, 33);
            dtpEnd.TabIndex = 9;
            lblSlots.ForeColor = Color.FromArgb(244, 244, 248);
            lblSlots.Name = "lblSlots";
            lblSlots.AutoSize = true;
            lblSlots.Text = "Max slots *";
            lblSlots.Font = new Font("Segoe UI", 9.5F);
            lblSlots.Location = new Point(20, 222);
            lblSlots.TabIndex = 10;
            numSlots.BorderStyle = BorderStyle.FixedSingle;
            numSlots.BackColor = Color.FromArgb(46, 47, 60);
            numSlots.ForeColor = Color.FromArgb(244, 244, 248);
            numSlots.Name = "numSlots";
            numSlots.Minimum = new decimal(new int[] {1, 0, 0, 0});
            numSlots.Maximum = new decimal(new int[] {200, 0, 0, 0});
            numSlots.Value = new decimal(new int[] {10, 0, 0, 0});
            numSlots.DecimalPlaces = 0;
            numSlots.ThousandsSeparator = true;
            numSlots.Font = new Font("Segoe UI", 9.5F);
            numSlots.Size = new Size(100, 25);
            numSlots.Location = new Point(160, 218);
            numSlots.TabIndex = 11;
            btnSave.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.Size = new Size(110, 34);
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Location = new Point(260, 274);
            btnSave.TabIndex = 12;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            btnCancel.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Location = new Point(380, 274);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 13;
            BackColor = Color.FromArgb(24, 25, 33);
            ForeColor = Color.FromArgb(244, 244, 248);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(500, 328);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Add Schedule";
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.Add(lblProgram);
            Controls.Add(cboProgram);
            Controls.Add(lblCoach);
            Controls.Add(cboCoach);
            Controls.Add(lblDay);
            Controls.Add(cboDay);
            Controls.Add(lblStart);
            Controls.Add(dtpStart);
            Controls.Add(lblEnd);
            Controls.Add(dtpEnd);
            Controls.Add(lblSlots);
            Controls.Add(numSlots);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.ComboBox cboProgram;
        private System.Windows.Forms.Label lblCoach;
        private System.Windows.Forms.ComboBox cboCoach;
        private System.Windows.Forms.Label lblDay;
        private System.Windows.Forms.ComboBox cboDay;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblSlots;
        private System.Windows.Forms.NumericUpDown numSlots;
        private FitZoneGym.Controls.ThemedButton btnSave;
        private FitZoneGym.Controls.ThemedButton btnCancel;
    }
}
