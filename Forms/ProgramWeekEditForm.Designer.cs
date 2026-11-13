namespace FitZoneGym.Forms
{
    partial class ProgramWeekEditForm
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
            lblWeek = new Label();
            numWeek = new NumericUpDown();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblDetails = new Label();
            txtDetails = new TextBox();
            btnSave = new FitZoneGym.Controls.ThemedButton();
            btnCancel = new FitZoneGym.Controls.ThemedButton();
            SuspendLayout();
            lblWeek.ForeColor = Color.FromArgb(244, 244, 248);
            lblWeek.Name = "lblWeek";
            lblWeek.AutoSize = true;
            lblWeek.Text = "Week no. *";
            lblWeek.Font = new Font("Segoe UI", 9.5F);
            lblWeek.Location = new Point(20, 22);
            lblWeek.TabIndex = 0;
            numWeek.BorderStyle = BorderStyle.FixedSingle;
            numWeek.BackColor = Color.FromArgb(46, 47, 60);
            numWeek.ForeColor = Color.FromArgb(244, 244, 248);
            numWeek.Name = "numWeek";
            numWeek.Minimum = new decimal(new int[] {1, 0, 0, 0});
            numWeek.Maximum = new decimal(new int[] {52, 0, 0, 0});
            numWeek.Value = new decimal(new int[] {1, 0, 0, 0});
            numWeek.DecimalPlaces = 0;
            numWeek.ThousandsSeparator = true;
            numWeek.Font = new Font("Segoe UI", 9.5F);
            numWeek.Size = new Size(100, 25);
            numWeek.Location = new Point(160, 18);
            numWeek.TabIndex = 1;
            lblTitle.ForeColor = Color.FromArgb(244, 244, 248);
            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = true;
            lblTitle.Text = "Title *";
            lblTitle.Font = new Font("Segoe UI", 9.5F);
            lblTitle.Location = new Point(20, 62);
            lblTitle.TabIndex = 2;
            txtTitle.BackColor = Color.FromArgb(46, 47, 60);
            txtTitle.ForeColor = Color.FromArgb(244, 244, 248);
            txtTitle.Name = "txtTitle";
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 9.5F);
            txtTitle.Size = new Size(320, 25);
            txtTitle.Location = new Point(160, 58);
            txtTitle.TabIndex = 3;
            lblDetails.ForeColor = Color.FromArgb(244, 244, 248);
            lblDetails.Name = "lblDetails";
            lblDetails.AutoSize = true;
            lblDetails.Text = "Workout plan";
            lblDetails.Font = new Font("Segoe UI", 9.5F);
            lblDetails.Location = new Point(20, 102);
            lblDetails.TabIndex = 4;
            txtDetails.BackColor = Color.FromArgb(46, 47, 60);
            txtDetails.ForeColor = Color.FromArgb(244, 244, 248);
            txtDetails.Name = "txtDetails";
            txtDetails.BorderStyle = BorderStyle.FixedSingle;
            txtDetails.Font = new Font("Segoe UI", 9.5F);
            txtDetails.Size = new Size(320, 110);
            txtDetails.Multiline = true;
            txtDetails.Location = new Point(160, 98);
            txtDetails.TabIndex = 5;
            btnSave.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.Size = new Size(110, 34);
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Location = new Point(260, 232);
            btnSave.TabIndex = 6;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            btnCancel.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Location = new Point(380, 232);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 7;
            BackColor = Color.FromArgb(24, 25, 33);
            ForeColor = Color.FromArgb(244, 244, 248);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(500, 286);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Add Week";
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.Add(lblWeek);
            Controls.Add(numWeek);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblDetails);
            Controls.Add(txtDetails);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWeek;
        private System.Windows.Forms.NumericUpDown numWeek;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.TextBox txtDetails;
        private FitZoneGym.Controls.ThemedButton btnSave;
        private FitZoneGym.Controls.ThemedButton btnCancel;
    }
}
