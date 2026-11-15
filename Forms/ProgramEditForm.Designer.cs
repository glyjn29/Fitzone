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
            ((System.ComponentModel.ISupportInitialize)numWeeks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFee).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSlots).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.5F);
            lblName.ForeColor = Color.FromArgb(244, 244, 248);
            lblName.Location = new Point(20, 22);
            lblName.Name = "lblName";
            lblName.Size = new Size(150, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Program name *";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(46, 47, 60);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5F);
            txtName.ForeColor = Color.FromArgb(244, 244, 248);
            txtName.Location = new Point(176, 18);
            txtName.Name = "txtName";
            txtName.Size = new Size(282, 33);
            txtName.TabIndex = 1;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 9.5F);
            lblDesc.ForeColor = Color.FromArgb(244, 244, 248);
            lblDesc.Location = new Point(20, 62);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(108, 25);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Description";
            // 
            // txtDesc
            // 
            txtDesc.BackColor = Color.FromArgb(46, 47, 60);
            txtDesc.BorderStyle = BorderStyle.FixedSingle;
            txtDesc.Font = new Font("Segoe UI", 9.5F);
            txtDesc.ForeColor = Color.FromArgb(244, 244, 248);
            txtDesc.Location = new Point(160, 58);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(298, 60);
            txtDesc.TabIndex = 3;
            // 
            // lblWeeks
            // 
            lblWeeks.AutoSize = true;
            lblWeeks.Font = new Font("Segoe UI", 9.5F);
            lblWeeks.ForeColor = Color.FromArgb(244, 244, 248);
            lblWeeks.Location = new Point(20, 142);
            lblWeeks.Name = "lblWeeks";
            lblWeeks.Size = new Size(167, 25);
            lblWeeks.TabIndex = 4;
            lblWeeks.Text = "Duration (weeks) *";
            // 
            // numWeeks
            // 
            numWeeks.BackColor = Color.FromArgb(46, 47, 60);
            numWeeks.BorderStyle = BorderStyle.FixedSingle;
            numWeeks.Font = new Font("Segoe UI", 9.5F);
            numWeeks.ForeColor = Color.FromArgb(244, 244, 248);
            numWeeks.Location = new Point(193, 139);
            numWeeks.Maximum = new decimal(new int[] { 52, 0, 0, 0 });
            numWeeks.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numWeeks.Name = "numWeeks";
            numWeeks.Size = new Size(147, 33);
            numWeeks.TabIndex = 5;
            numWeeks.ThousandsSeparator = true;
            numWeeks.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Font = new Font("Segoe UI", 9.5F);
            lblFee.ForeColor = Color.FromArgb(244, 244, 248);
            lblFee.Location = new Point(20, 182);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(54, 25);
            lblFee.TabIndex = 6;
            lblFee.Text = "Fee *";
            // 
            // numFee
            // 
            numFee.BackColor = Color.FromArgb(46, 47, 60);
            numFee.BorderStyle = BorderStyle.FixedSingle;
            numFee.DecimalPlaces = 2;
            numFee.Font = new Font("Segoe UI", 9.5F);
            numFee.ForeColor = Color.FromArgb(244, 244, 248);
            numFee.Location = new Point(160, 178);
            numFee.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numFee.Name = "numFee";
            numFee.Size = new Size(160, 33);
            numFee.TabIndex = 7;
            numFee.ThousandsSeparator = true;
            // 
            // lblSlots
            // 
            lblSlots.AutoSize = true;
            lblSlots.Font = new Font("Segoe UI", 9.5F);
            lblSlots.ForeColor = Color.FromArgb(244, 244, 248);
            lblSlots.Location = new Point(20, 222);
            lblSlots.Name = "lblSlots";
            lblSlots.Size = new Size(104, 25);
            lblSlots.TabIndex = 8;
            lblSlots.Text = "Max slots *";
            // 
            // numSlots
            // 
            numSlots.BackColor = Color.FromArgb(46, 47, 60);
            numSlots.BorderStyle = BorderStyle.FixedSingle;
            numSlots.Font = new Font("Segoe UI", 9.5F);
            numSlots.ForeColor = Color.FromArgb(244, 244, 248);
            numSlots.Location = new Point(160, 218);
            numSlots.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numSlots.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSlots.Name = "numSlots";
            numSlots.Size = new Size(134, 33);
            numSlots.TabIndex = 9;
            numSlots.ThousandsSeparator = true;
            numSlots.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 106, 0);
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnSave.Location = new Point(228, 274);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 34);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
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
            btnCancel.Location = new Point(348, 274);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // ProgramEditForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(24, 25, 33);
            CancelButton = btnCancel;
            ClientSize = new Size(475, 328);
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
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(244, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProgramEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Program";
            ((System.ComponentModel.ISupportInitialize)numWeeks).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFee).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSlots).EndInit();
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
