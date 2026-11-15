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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            dgvWeeks = new FitZoneGym.Controls.ThemedGrid();
            btnAdd = new FitZoneGym.Controls.ThemedButton();
            btnEdit = new FitZoneGym.Controls.ThemedButton();
            btnDelete = new FitZoneGym.Controls.ThemedButton();
            btnClose = new FitZoneGym.Controls.ThemedButton();
            ((System.ComponentModel.ISupportInitialize)dgvWeeks).BeginInit();
            SuspendLayout();
            // 
            // dgvWeeks
            // 
            dgvWeeks.AllowUserToAddRows = false;
            dgvWeeks.AllowUserToDeleteRows = false;
            dgvWeeks.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvWeeks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvWeeks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWeeks.BackgroundColor = Color.FromArgb(35, 36, 47);
            dgvWeeks.BorderStyle = BorderStyle.None;
            dgvWeeks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvWeeks.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvWeeks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvWeeks.ColumnHeadersHeight = 38;
            dgvWeeks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(244, 244, 248);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvWeeks.DefaultCellStyle = dataGridViewCellStyle3;
            dgvWeeks.EnableHeadersVisualStyles = false;
            dgvWeeks.Font = new Font("Segoe UI", 9.5F);
            dgvWeeks.GridColor = Color.FromArgb(48, 50, 64);
            dgvWeeks.Location = new Point(20, 20);
            dgvWeeks.MultiSelect = false;
            dgvWeeks.Name = "dgvWeeks";
            dgvWeeks.ReadOnly = true;
            dgvWeeks.RowHeadersVisible = false;
            dgvWeeks.RowHeadersWidth = 62;
            dgvWeeks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWeeks.Size = new Size(680, 290);
            dgvWeeks.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 106, 0);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnAdd.Location = new Point(20, 328);
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "+ Add Week";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(46, 47, 60);
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEdit.ForeColor = Color.FromArgb(244, 244, 248);
            btnEdit.Location = new Point(150, 328);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 34);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 68, 68);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 113, 113);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Kind = FitZoneGym.Controls.ButtonKind.Danger;
            btnDelete.Location = new Point(260, 328);
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 34);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(46, 47, 60);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(244, 244, 248);
            btnClose.Location = new Point(600, 328);
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 34);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // ProgramWeeksForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(24, 25, 33);
            CancelButton = btnClose;
            ClientSize = new Size(720, 382);
            Controls.Add(dgvWeeks);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnClose);
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.FromArgb(244, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProgramWeeksForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Weekly Plan";
          
            ((System.ComponentModel.ISupportInitialize)dgvWeeks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FitZoneGym.Controls.ThemedGrid dgvWeeks;
        private FitZoneGym.Controls.ThemedButton btnAdd;
        private FitZoneGym.Controls.ThemedButton btnEdit;
        private FitZoneGym.Controls.ThemedButton btnDelete;
        private FitZoneGym.Controls.ThemedButton btnClose;
    }
}
