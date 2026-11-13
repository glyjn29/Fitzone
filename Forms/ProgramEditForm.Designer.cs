namespace FitZoneGym.Forms
{
    partial class ProgramEditForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblDesc = new Label();
            txtDesc = new TextBox();
            lblWeeks = new Label();
            numWeeks = new NumericUpDown();
            lblFee = new Label();
            numFee = new NumericUpDown();
            lblSlots = new Label();
            numSlots = new NumericUpDown();
            btnSave = new FitZoneGym.Controls.ThemedButton();
            btnCancel = new FitZoneGym.Controls.ThemedButton();
            SuspendLayout();
            lblName.ForeColor = Color.FromArgb(244, 244, 248);
            lblName.Name = "lblName";
            lblName.AutoSize = true;
            lblName.Text = "Program name *";
            lblName.Font = new Font("Segoe UI", 9.5F);
            lblName.Location = new Point(20, 22);
            lblName.TabIndex = 0;
            txtName.BackColor = Color.FromArgb(46, 47, 60);
            txtName.ForeColor = Color.FromArgb(244, 244, 248);
            txtName.Name = "txtName";
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5F);
            txtName.Size = new Size(280, 25);
            txtName.Location = new Point(160, 18);
            txtName.TabIndex = 1;
            lblDesc.ForeColor = Color.FromArgb(244, 244, 248);
            lblDesc.Name = "lblDesc";
            lblDesc.AutoSize = true;
            lblDesc.Text = "Description";
            lblDesc.Font = new Font("Segoe UI", 9.5F);
            lblDesc.Location = new Point(20, 62);
            lblDesc.TabIndex = 2;
            txtDesc.BackColor = Color.FromArgb(46, 47, 60);
            txtDesc.ForeColor = Color.FromArgb(244, 244, 248);
            txtDesc.Name = "txtDesc";
            txtDesc.BorderStyle = BorderStyle.FixedSingle;
            txtDesc.Font = new Font("Segoe UI", 9.5F);
            txtDesc.Size = new Size(280, 60);
            txtDesc.Multiline = true;
            txtDesc.Location = new Point(160, 58);
            txtDesc.TabIndex = 3;
            lblWeeks.ForeColor = Color.FromArgb(244, 244, 248);
            lblWeeks.Name = "lblWeeks";
            lblWeeks.AutoSize = true;
            lblWeeks.Text = "Duration (weeks) *";
            lblWeeks.Font = new Font("Segoe UI", 9.5F);
            lblWeeks.Location = new Point(20, 142);
            lblWeeks.TabIndex = 4;
            numWeeks.BorderStyle = BorderStyle.FixedSingle;
            numWeeks.BackColor = Color.FromArgb(46, 47, 60);
            numWeeks.ForeColor = Color.FromArgb(244, 244, 248);
            numWeeks.Name = "numWeeks";
            numWeeks.Minimum = new decimal(new int[] {1, 0, 0, 0});
            numWeeks.Maximum = new decimal(new int[] {52, 0, 0, 0});
            numWeeks.Value = new decimal(new int[] {4, 0, 0, 0});
            numWeeks.DecimalPlaces = 0;
            numWeeks.ThousandsSeparator = true;
            numWeeks.Font = new Font("Segoe UI", 9.5F);
            numWeeks.Size = new Size(120, 25);
            numWeeks.Location = new Point(160, 138);
            numWeeks.TabIndex = 5;
            lblFee.ForeColor = Color.FromArgb(244, 244, 248);
            lblFee.Name = "lblFee";
            lblFee.AutoSize = true;
            lblFee.Text = "Fee *";
            lblFee.Font = new Font("Segoe UI", 9.5F);
            lblFee.Location = new Point(20, 182);
            lblFee.TabIndex = 6;
            numFee.BorderStyle = BorderStyle.FixedSingle;
            numFee.BackColor = Color.FromArgb(46, 47, 60);
            numFee.ForeColor = Color.FromArgb(244, 244, 248);
            numFee.Name = "numFee";
            numFee.Minimum = new decimal(new int[] {0, 0, 0, 0});
            numFee.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            numFee.Value = new decimal(new int[] {0, 0, 0, 0});
            numFee.DecimalPlaces = 2;
            numFee.ThousandsSeparator = true;
            numFee.Font = new Font("Segoe UI", 9.5F);
            numFee.Size = new Size(160, 25);
            numFee.Location = new Point(160, 178);
            numFee.TabIndex = 7;
            lblSlots.ForeColor = Color.FromArgb(244, 244, 248);
            lblSlots.Name = "lblSlots";
            lblSlots.AutoSize = true;
            lblSlots.Text = "Max slots *";
            lblSlots.Font = new Font("Segoe UI", 9.5F);
            lblSlots.Location = new Point(20, 222);
            lblSlots.TabIndex = 8;
            numSlots.BorderStyle = BorderStyle.FixedSingle;
            numSlots.BackColor = Color.FromArgb(46, 47, 60);
            numSlots.ForeColor = Color.FromArgb(244, 244, 248);
            numSlots.Name = "numSlots";
            numSlots.Minimum = new decimal(new int[] {1, 0, 0, 0});
            numSlots.Maximum = new decimal(new int[] {200, 0, 0, 0});
            numSlots.Value = new decimal(new int[] {20, 0, 0, 0});
            numSlots.DecimalPlaces = 0;
            numSlots.ThousandsSeparator = true;
            numSlots.Font = new Font("Segoe UI", 9.5F);
            numSlots.Size = new Size(120, 25);
            numSlots.Location = new Point(160, 218);
            numSlots.TabIndex = 9;
            btnSave.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.Size = new Size(110, 34);
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Location = new Point(220, 274);
            btnSave.TabIndex = 10;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            btnCancel.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Location = new Point(340, 274);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 11;
            BackColor = Color.FromArgb(24, 25, 33);
            ForeColor = Color.FromArgb(244, 244, 248);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(460, 328);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Add Program";
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblDesc);
            Controls.Add(txtDesc);
            Controls.Add(lblWeeks);
            Controls.Add(numWeeks);
            Controls.Add(lblFee);
            Controls.Add(numFee);
            Controls.Add(lblSlots);
            Controls.Add(numSlots);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblWeeks;
        private System.Windows.Forms.NumericUpDown numWeeks;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.NumericUpDown numFee;
        private System.Windows.Forms.Label lblSlots;
        private System.Windows.Forms.NumericUpDown numSlots;
        private FitZoneGym.Controls.ThemedButton btnSave;
        private FitZoneGym.Controls.ThemedButton btnCancel;
    }
}
