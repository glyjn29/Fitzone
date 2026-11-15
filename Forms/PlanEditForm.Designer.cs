namespace FitZoneGym.Forms
{
    partial class PlanEditForm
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
            lblMonths = new Label();
            numMonths = new NumericUpDown();
            lblFee = new Label();
            numFee = new NumericUpDown();
            lblDesc = new Label();
            txtDesc = new TextBox();
            btnSave = new FitZoneGym.Controls.ThemedButton();
            btnCancel = new FitZoneGym.Controls.ThemedButton();
            ((System.ComponentModel.ISupportInitialize)numMonths).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFee).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.5F);
            lblName.ForeColor = Color.FromArgb(244, 244, 248);
            lblName.Location = new Point(20, 22);
            lblName.Name = "lblName";
            lblName.Size = new Size(114, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Plan name *";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(46, 47, 60);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5F);
            txtName.ForeColor = Color.FromArgb(244, 244, 248);
            txtName.Location = new Point(160, 18);
            txtName.Name = "txtName";
            txtName.Size = new Size(280, 33);
            txtName.TabIndex = 1;
            // 
            // lblMonths
            // 
            lblMonths.AutoSize = true;
            lblMonths.Font = new Font("Segoe UI", 9.5F);
            lblMonths.ForeColor = Color.FromArgb(244, 244, 248);
            lblMonths.Location = new Point(20, 62);
            lblMonths.Name = "lblMonths";
            lblMonths.Size = new Size(179, 25);
            lblMonths.TabIndex = 2;
            lblMonths.Text = "Duration (months) *";
            // 
            // numMonths
            // 
            numMonths.BackColor = Color.FromArgb(46, 47, 60);
            numMonths.BorderStyle = BorderStyle.FixedSingle;
            numMonths.Font = new Font("Segoe UI", 9.5F);
            numMonths.ForeColor = Color.FromArgb(244, 244, 248);
            numMonths.Location = new Point(200, 57);
            numMonths.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numMonths.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMonths.Name = "numMonths";
            numMonths.Size = new Size(146, 33);
            numMonths.TabIndex = 3;
            numMonths.ThousandsSeparator = true;
            numMonths.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Font = new Font("Segoe UI", 9.5F);
            lblFee.ForeColor = Color.FromArgb(244, 244, 248);
            lblFee.Location = new Point(20, 102);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(54, 25);
            lblFee.TabIndex = 4;
            lblFee.Text = "Fee *";
            // 
            // numFee
            // 
            numFee.BackColor = Color.FromArgb(46, 47, 60);
            numFee.BorderStyle = BorderStyle.FixedSingle;
            numFee.DecimalPlaces = 2;
            numFee.Font = new Font("Segoe UI", 9.5F);
            numFee.ForeColor = Color.FromArgb(244, 244, 248);
            numFee.Location = new Point(160, 98);
            numFee.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numFee.Name = "numFee";
            numFee.Size = new Size(160, 33);
            numFee.TabIndex = 5;
            numFee.ThousandsSeparator = true;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 9.5F);
            lblDesc.ForeColor = Color.FromArgb(244, 244, 248);
            lblDesc.Location = new Point(20, 142);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(108, 25);
            lblDesc.TabIndex = 6;
            lblDesc.Text = "Description";
            // 
            // txtDesc
            // 
            txtDesc.BackColor = Color.FromArgb(46, 47, 60);
            txtDesc.BorderStyle = BorderStyle.FixedSingle;
            txtDesc.Font = new Font("Segoe UI", 9.5F);
            txtDesc.ForeColor = Color.FromArgb(244, 244, 248);
            txtDesc.Location = new Point(160, 138);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(280, 60);
            txtDesc.TabIndex = 7;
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
            btnSave.Location = new Point(220, 216);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 34);
            btnSave.TabIndex = 8;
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
            btnCancel.Location = new Point(340, 216);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // PlanEditForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(24, 25, 33);
            CancelButton = btnCancel;
            ClientSize = new Size(460, 270);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblMonths);
            Controls.Add(numMonths);
            Controls.Add(lblFee);
            Controls.Add(numFee);
            Controls.Add(lblDesc);
            Controls.Add(txtDesc);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(244, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PlanEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Plan";
            ((System.ComponentModel.ISupportInitialize)numMonths).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblMonths;
        private System.Windows.Forms.NumericUpDown numMonths;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.NumericUpDown numFee;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private FitZoneGym.Controls.ThemedButton btnSave;
        private FitZoneGym.Controls.ThemedButton btnCancel;
    }
}
