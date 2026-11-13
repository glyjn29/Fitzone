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
            lblName.ForeColor = Color.FromArgb(244, 244, 248);
            lblName.Name = "lblName";
            lblName.AutoSize = true;
            lblName.Text = "Full name *";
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
            lblContact.ForeColor = Color.FromArgb(244, 244, 248);
            lblContact.Name = "lblContact";
            lblContact.AutoSize = true;
            lblContact.Text = "Contact number";
            lblContact.Font = new Font("Segoe UI", 9.5F);
            lblContact.Location = new Point(20, 62);
            lblContact.TabIndex = 2;
            txtContact.BackColor = Color.FromArgb(46, 47, 60);
            txtContact.ForeColor = Color.FromArgb(244, 244, 248);
            txtContact.Name = "txtContact";
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.Font = new Font("Segoe UI", 9.5F);
            txtContact.Size = new Size(280, 25);
            txtContact.Location = new Point(160, 58);
            txtContact.TabIndex = 3;
            lblEmail.ForeColor = Color.FromArgb(244, 244, 248);
            lblEmail.Name = "lblEmail";
            lblEmail.AutoSize = true;
            lblEmail.Text = "Email";
            lblEmail.Font = new Font("Segoe UI", 9.5F);
            lblEmail.Location = new Point(20, 102);
            lblEmail.TabIndex = 4;
            txtEmail.BackColor = Color.FromArgb(46, 47, 60);
            txtEmail.ForeColor = Color.FromArgb(244, 244, 248);
            txtEmail.Name = "txtEmail";
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Size = new Size(280, 25);
            txtEmail.Location = new Point(160, 98);
            txtEmail.TabIndex = 5;
            lblSpecialty.ForeColor = Color.FromArgb(244, 244, 248);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.AutoSize = true;
            lblSpecialty.Text = "Specialty";
            lblSpecialty.Font = new Font("Segoe UI", 9.5F);
            lblSpecialty.Location = new Point(20, 142);
            lblSpecialty.TabIndex = 6;
            txtSpecialty.BackColor = Color.FromArgb(46, 47, 60);
            txtSpecialty.ForeColor = Color.FromArgb(244, 244, 248);
            txtSpecialty.Name = "txtSpecialty";
            txtSpecialty.BorderStyle = BorderStyle.FixedSingle;
            txtSpecialty.Font = new Font("Segoe UI", 9.5F);
            txtSpecialty.Size = new Size(280, 25);
            txtSpecialty.Location = new Point(160, 138);
            txtSpecialty.TabIndex = 7;
            btnSave.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.Size = new Size(110, 34);
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Location = new Point(220, 196);
            btnSave.TabIndex = 8;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            btnCancel.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(110, 34);
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Location = new Point(340, 196);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 9;
            BackColor = Color.FromArgb(24, 25, 33);
            ForeColor = Color.FromArgb(244, 244, 248);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(460, 250);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Add Coach";
            AcceptButton = btnSave;
            CancelButton = btnCancel;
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
