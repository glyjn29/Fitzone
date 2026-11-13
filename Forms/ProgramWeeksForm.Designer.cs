namespace FitZoneGym.Forms
{
    partial class ProgramWeeksForm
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
            dgvWeeks = new FitZoneGym.Controls.ThemedGrid();
            btnAdd = new FitZoneGym.Controls.ThemedButton();
            btnEdit = new FitZoneGym.Controls.ThemedButton();
            btnDelete = new FitZoneGym.Controls.ThemedButton();
            btnClose = new FitZoneGym.Controls.ThemedButton();
            SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeeks).BeginInit();
            dgvWeeks.Location = new Point(20, 20);
            dgvWeeks.Name = "dgvWeeks";
            dgvWeeks.RowHeadersWidth = 62;
            dgvWeeks.Size = new Size(680, 290);
            dgvWeeks.TabIndex = 0;
            btnAdd.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Add Week";
            btnAdd.Size = new Size(120, 34);
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.Location = new Point(20, 328);
            btnAdd.TabIndex = 1;
            btnAdd.Click += new System.EventHandler(btnAdd_Click);
            btnEdit.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnEdit.Name = "btnEdit";
            btnEdit.Text = "Edit";
            btnEdit.Size = new Size(100, 34);
            btnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Location = new Point(150, 328);
            btnEdit.TabIndex = 2;
            btnEdit.Click += new System.EventHandler(btnEdit_Click);
            btnDelete.Kind = FitZoneGym.Controls.ButtonKind.Danger;
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete";
            btnDelete.Size = new Size(100, 34);
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Location = new Point(260, 328);
            btnDelete.TabIndex = 3;
            btnDelete.Click += new System.EventHandler(btnDelete_Click);
            btnClose.Kind = FitZoneGym.Controls.ButtonKind.Secondary;
            btnClose.Name = "btnClose";
            btnClose.Text = "Close";
            btnClose.Size = new Size(100, 34);
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Location = new Point(600, 328);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.TabIndex = 4;
            BackColor = Color.FromArgb(24, 25, 33);
            ForeColor = Color.FromArgb(244, 244, 248);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(720, 382);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            Text = "Weekly Plan";
            CancelButton = btnClose;
            Controls.Add(dgvWeeks);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnClose);
            ((System.ComponentModel.ISupportInitialize)dgvWeeks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FitZoneGym.Controls.ThemedGrid dgvWeeks;
        private FitZoneGym.Controls.ThemedButton btnAdd;
        private FitZoneGym.Controls.ThemedButton btnEdit;
        private FitZoneGym.Controls.ThemedButton btnDelete;
        private FitZoneGym.Controls.ThemedButton btnClose;
    }
}
