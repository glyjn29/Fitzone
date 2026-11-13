namespace FitZoneGym.Forms
{
    partial class EnrollForm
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
            lblMember = new Label();
            memberPicker = new FitZoneGym.Controls.MemberPicker();
            lblProgram = new Label();
            cboProgram = new ComboBox();
            lblSchedule = new Label();
            cboSchedule = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblDiscount = new Label();
            numDiscount = new NumericUpDown();
            lblSummary = new Label();
            btnEnroll = new FitZoneGym.Controls.ThemedButton();
            btnCancel = new FitZoneGym.Controls.ThemedButton();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            SuspendLayout();
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Font = new Font("Segoe UI", 9.5F);
            lblMember.ForeColor = Color.FromArgb(244, 244, 248);
            lblMember.Location = new Point(20, 22);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(96, 25);
            lblMember.TabIndex = 1;
            lblMember.Text = "Member *";
            // 
            // memberPicker
            // 
            memberPicker.AutoSize = true;
            memberPicker.BackColor = Color.Transparent;
            memberPicker.Location = new Point(160, 16);
            memberPicker.Name = "memberPicker";
            memberPicker.Size = new Size(714, 39);
            memberPicker.TabIndex = 2;
            memberPicker.WrapContents = false;
            memberPicker.MemberChanged += memberPicker_MemberChanged;
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Font = new Font("Segoe UI", 9.5F);
            lblProgram.ForeColor = Color.FromArgb(244, 244, 248);
            lblProgram.Location = new Point(20, 62);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(98, 25);
            lblProgram.TabIndex = 3;
            lblProgram.Text = "Program *";
            // 
            // cboProgram
            // 
            cboProgram.BackColor = Color.FromArgb(46, 47, 60);
            cboProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProgram.FlatStyle = FlatStyle.Flat;
            cboProgram.Font = new Font("Segoe UI", 9.5F);
            cboProgram.ForeColor = Color.FromArgb(244, 244, 248);
            cboProgram.Location = new Point(160, 58);
            cboProgram.Name = "cboProgram";
            cboProgram.Size = new Size(480, 33);
            cboProgram.TabIndex = 4;
            cboProgram.SelectedIndexChanged += cboProgram_SelectedIndexChanged;
            // 
            // lblSchedule
            // 
            lblSchedule.AutoSize = true;
            lblSchedule.Font = new Font("Segoe UI", 9.5F);
            lblSchedule.ForeColor = Color.FromArgb(244, 244, 248);
            lblSchedule.Location = new Point(20, 102);
            lblSchedule.Name = "lblSchedule";
            lblSchedule.Size = new Size(169, 25);
            lblSchedule.TabIndex = 5;
            lblSchedule.Text = "Schedule / coach *";
            // 
            // cboSchedule
            // 
            cboSchedule.BackColor = Color.FromArgb(46, 47, 60);
            cboSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSchedule.FlatStyle = FlatStyle.Flat;
            cboSchedule.Font = new Font("Segoe UI", 9.5F);
            cboSchedule.ForeColor = Color.FromArgb(244, 244, 248);
            cboSchedule.Location = new Point(160, 98);
            cboSchedule.Name = "cboSchedule";
            cboSchedule.Size = new Size(560, 33);
            cboSchedule.TabIndex = 6;
            cboSchedule.SelectedIndexChanged += cboSchedule_SelectedIndexChanged;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Font = new Font("Segoe UI", 9.5F);
            lblStart.ForeColor = Color.FromArgb(244, 244, 248);
            lblStart.Location = new Point(20, 142);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(105, 25);
            lblStart.TabIndex = 7;
            lblStart.Text = "Start date *";
            // 
            // dtpStart
            // 
            dtpStart.CalendarForeColor = Color.FromArgb(244, 244, 248);
            dtpStart.CalendarMonthBackground = Color.FromArgb(46, 47, 60);
            dtpStart.CalendarTitleBackColor = Color.FromArgb(255, 106, 0);
            dtpStart.CalendarTitleForeColor = Color.White;
            dtpStart.CalendarTrailingForeColor = Color.FromArgb(152, 155, 172);
            dtpStart.Font = new Font("Segoe UI", 9.5F);
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(160, 138);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(140, 33);
            dtpStart.TabIndex = 8;
            dtpStart.ValueChanged += dtpStart_ValueChanged;
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI", 9.5F);
            lblDiscount.ForeColor = Color.FromArgb(244, 244, 248);
            lblDiscount.Location = new Point(20, 182);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(119, 25);
            lblDiscount.TabIndex = 9;
            lblDiscount.Text = "Discount (%)";
            // 
            // numDiscount
            // 
            numDiscount.BackColor = Color.FromArgb(46, 47, 60);
            numDiscount.BorderStyle = BorderStyle.FixedSingle;
            numDiscount.Font = new Font("Segoe UI", 9.5F);
            numDiscount.ForeColor = Color.FromArgb(244, 244, 248);
            numDiscount.Location = new Point(160, 178);
            numDiscount.Name = "numDiscount";
            numDiscount.Size = new Size(90, 33);
            numDiscount.TabIndex = 10;
            numDiscount.ThousandsSeparator = true;
            numDiscount.ValueChanged += numDiscount_ValueChanged;
            // 
            // lblSummary
            // 
            lblSummary.Font = new Font("Segoe UI", 9.5F);
            lblSummary.ForeColor = Color.FromArgb(152, 155, 172);
            lblSummary.Location = new Point(160, 222);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(720, 70);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Runs Jan 1, 2026 to Feb 26, 2026   |   Fee 0.00   |   Discount 0.00   |   Total 0.00";
            // 
            // btnEnroll
            // 
            btnEnroll.BackColor = Color.FromArgb(255, 106, 0);
            btnEnroll.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnEnroll.FlatAppearance.BorderSize = 0;
            btnEnroll.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnEnroll.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnEnroll.FlatStyle = FlatStyle.Flat;
            btnEnroll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEnroll.ForeColor = Color.White;
            btnEnroll.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnEnroll.Location = new Point(650, 304);
            btnEnroll.Margin = new Padding(0, 0, 8, 0);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(110, 34);
            btnEnroll.TabIndex = 11;
            btnEnroll.Text = "Enroll";
            btnEnroll.UseVisualStyleBackColor = false;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(46, 47, 60);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(244, 244, 248);
            btnCancel.Location = new Point(770, 304);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // EnrollForm
            // 
            AcceptButton = btnEnroll;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(24, 25, 33);
            CancelButton = btnCancel;
            ClientSize = new Size(900, 358);
            Controls.Add(lblMember);
            Controls.Add(memberPicker);
            Controls.Add(lblProgram);
            Controls.Add(cboProgram);
            Controls.Add(lblSchedule);
            Controls.Add(cboSchedule);
            Controls.Add(lblStart);
            Controls.Add(dtpStart);
            Controls.Add(lblDiscount);
            Controls.Add(numDiscount);
            Controls.Add(lblSummary);
            Controls.Add(btnEnroll);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(244, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EnrollForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enroll Member in Program";
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMember;
        private FitZoneGym.Controls.MemberPicker memberPicker;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.ComboBox cboProgram;
        private System.Windows.Forms.Label lblSchedule;
        private System.Windows.Forms.ComboBox cboSchedule;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Label lblSummary;
        private FitZoneGym.Controls.ThemedButton btnEnroll;
        private FitZoneGym.Controls.ThemedButton btnCancel;
    }
}
