namespace FitZoneGym.Forms
{
    partial class CoachEditForm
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
            lblContact = new Label();
            txtContact = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblSpecialty = new Label();
            txtSpecialty = new TextBox();
            btnSave = new FitZoneGym.Controls.ThemedButton();
            btnCancel = new FitZoneGym.Controls.ThemedButton();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.5F);
            lblName.ForeColor = Color.FromArgb(244, 244, 248);
            lblName.Location = new Point(20, 22);
            lblName.Name = "lblName";
            lblName.Size = new Size(107, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Full name *";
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
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9.5F);
            lblContact.ForeColor = Color.FromArgb(244, 244, 248);
            lblContact.Location = new Point(20, 62);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(148, 25);
            lblContact.TabIndex = 2;
            lblContact.Text = "Contact number";
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.FromArgb(46, 47, 60);
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.Font = new Font("Segoe UI", 9.5F);
            txtContact.ForeColor = Color.FromArgb(244, 244, 248);
            txtContact.Location = new Point(174, 58);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(266, 33);
            txtContact.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F);
            lblEmail.ForeColor = Color.FromArgb(244, 244, 248);
            lblEmail.Location = new Point(20, 102);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(46, 47, 60);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.ForeColor = Color.FromArgb(244, 244, 248);
            txtEmail.Location = new Point(160, 98);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(280, 33);
            txtEmail.TabIndex = 5;
            // 
            // lblSpecialty
            // 
            lblSpecialty.AutoSize = true;
            lblSpecialty.Font = new Font("Segoe UI", 9.5F);
            lblSpecialty.ForeColor = Color.FromArgb(244, 244, 248);
            lblSpecialty.Location = new Point(20, 142);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Size = new Size(87, 25);
            lblSpecialty.TabIndex = 6;
            lblSpecialty.Text = "Specialty";
            // 
            // txtSpecialty
            // 
            txtSpecialty.BackColor = Color.FromArgb(46, 47, 60);
            txtSpecialty.BorderStyle = BorderStyle.FixedSingle;
            txtSpecialty.Font = new Font("Segoe UI", 9.5F);
            txtSpecialty.ForeColor = Color.FromArgb(244, 244, 248);
            txtSpecialty.Location = new Point(160, 138);
            txtSpecialty.Name = "txtSpecialty";
            txtSpecialty.Size = new Size(280, 33);
            txtSpecialty.TabIndex = 7;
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
            btnSave.Location = new Point(220, 196);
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
            btnCancel.Location = new Point(340, 196);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // CoachEditForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(24, 25, 33);
            CancelButton = btnCancel;
            ClientSize = new Size(460, 250);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblContact);
            Controls.Add(txtContact);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblSpecialty);
            Controls.Add(txtSpecialty);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(244, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CoachEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Coach";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblSpecialty;
        private System.Windows.Forms.TextBox txtSpecialty;
        private FitZoneGym.Controls.ThemedButton btnSave;
        private FitZoneGym.Controls.ThemedButton btnCancel;
    }
}
