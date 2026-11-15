namespace FitZoneGym.Forms
{
    partial class ProgramsForm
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            tabs = new FitZoneGym.Controls.ThemedTabControl();
            pageEnroll = new TabPage();
            layoutEnroll = new TableLayoutPanel();
            dgvEnroll = new FitZoneGym.Controls.ThemedGrid();
            footerEnroll = new Panel();
            label1 = new Label();
            cboProgramFilter = new ComboBox();
            lblShow = new Label();
            cboStatus = new ComboBox();
            btnEnroll = new FitZoneGym.Controls.ThemedButton();
            btnAttendance = new FitZoneGym.Controls.ThemedButton();
            btnComplete = new FitZoneGym.Controls.ThemedButton();
            btnCancelEnroll = new FitZoneGym.Controls.ThemedButton();
            pagePrograms = new TabPage();
            layoutPrograms = new TableLayoutPanel();
            dgvPrograms = new FitZoneGym.Controls.ThemedGrid();
            footerPrograms = new Panel();
            btnProgAdd = new FitZoneGym.Controls.ThemedButton();
            btnProgEdit = new FitZoneGym.Controls.ThemedButton();
            btnProgToggle = new FitZoneGym.Controls.ThemedButton();
            btnWeeks = new FitZoneGym.Controls.ThemedButton();
            pageSchedules = new TabPage();
            layoutSchedules = new TableLayoutPanel();
            dgvSchedules = new FitZoneGym.Controls.ThemedGrid();
            footerSchedules = new Panel();
            btnSchedAdd = new FitZoneGym.Controls.ThemedButton();
            btnSchedEdit = new FitZoneGym.Controls.ThemedButton();
            btnSchedDelete = new FitZoneGym.Controls.ThemedButton();
            pageCoaches = new TabPage();
            layoutCoaches = new TableLayoutPanel();
            dgvCoaches = new FitZoneGym.Controls.ThemedGrid();
            footerCoaches = new Panel();
            btnCoachAdd = new FitZoneGym.Controls.ThemedButton();
            btnCoachEdit = new FitZoneGym.Controls.ThemedButton();
            btnCoachToggle = new FitZoneGym.Controls.ThemedButton();
            contentPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            tabs.SuspendLayout();
            pageEnroll.SuspendLayout();
            layoutEnroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEnroll).BeginInit();
            footerEnroll.SuspendLayout();
            pagePrograms.SuspendLayout();
            layoutPrograms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).BeginInit();
            footerPrograms.SuspendLayout();
            pageSchedules.SuspendLayout();
            layoutSchedules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
            footerSchedules.SuspendLayout();
            pageCoaches.SuspendLayout();
            layoutCoaches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCoaches).BeginInit();
            footerCoaches.SuspendLayout();
            SuspendLayout();
            // 
            // contentPanel
            // 
            contentPanel.Controls.Add(tabs);
            contentPanel.Size = new Size(1244, 636);
            // 
            // headerPanel
            // 
            headerPanel.Size = new Size(1244, 56);
            // 
            // titleLabel
            // 
            titleLabel.Size = new Size(1208, 48);
            titleLabel.Text = "Programs and Coaching";
            // 
            // tabs
            // 
            tabs.Controls.Add(pageEnroll);
            tabs.Controls.Add(pagePrograms);
            tabs.Controls.Add(pageSchedules);
            tabs.Controls.Add(pageCoaches);
            tabs.Dock = DockStyle.Fill;
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.ItemSize = new Size(170, 38);
            tabs.Location = new Point(16, 16);
            tabs.Name = "tabs";
            tabs.Padding = new Point(14, 6);
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1212, 604);
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.TabIndex = 32;
            // 
            // pageEnroll
            // 
            pageEnroll.BackColor = Color.FromArgb(24, 25, 33);
            pageEnroll.Controls.Add(layoutEnroll);
            pageEnroll.Location = new Point(4, 42);
            pageEnroll.Name = "pageEnroll";
            pageEnroll.Padding = new Padding(0, 10, 0, 0);
            pageEnroll.Size = new Size(1204, 558);
            pageEnroll.TabIndex = 7;
            pageEnroll.Text = "Enrollments";
            // 
            // layoutEnroll
            // 
            layoutEnroll.BackColor = Color.FromArgb(24, 25, 33);
            layoutEnroll.ColumnCount = 1;
            layoutEnroll.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutEnroll.Controls.Add(dgvEnroll, 0, 0);
            layoutEnroll.Controls.Add(footerEnroll, 0, 1);
            layoutEnroll.Dock = DockStyle.Fill;
            layoutEnroll.Location = new Point(0, 10);
            layoutEnroll.Name = "layoutEnroll";
            layoutEnroll.RowCount = 2;
            layoutEnroll.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutEnroll.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layoutEnroll.Size = new Size(1204, 548);
            layoutEnroll.TabIndex = 8;
            // 
            // dgvEnroll
            // 
            dgvEnroll.AllowUserToAddRows = false;
            dgvEnroll.AllowUserToDeleteRows = false;
            dgvEnroll.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvEnroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEnroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnroll.BackgroundColor = Color.FromArgb(35, 36, 47);
            dgvEnroll.BorderStyle = BorderStyle.None;
            dgvEnroll.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEnroll.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvEnroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEnroll.ColumnHeadersHeight = 38;
            dgvEnroll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(244, 244, 248);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvEnroll.DefaultCellStyle = dataGridViewCellStyle3;
            dgvEnroll.Dock = DockStyle.Fill;
            dgvEnroll.EnableHeadersVisualStyles = false;
            dgvEnroll.Font = new Font("Segoe UI", 9.5F);
            dgvEnroll.GridColor = Color.FromArgb(48, 50, 64);
            dgvEnroll.Location = new Point(3, 3);
            dgvEnroll.MultiSelect = false;
            dgvEnroll.Name = "dgvEnroll";
            dgvEnroll.ReadOnly = true;
            dgvEnroll.RowHeadersVisible = false;
            dgvEnroll.RowHeadersWidth = 62;
            dgvEnroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnroll.Size = new Size(1198, 492);
            dgvEnroll.TabIndex = 6;
            dgvEnroll.CellContentClick += dgvEnroll_CellContentClick;
            dgvEnroll.CellDoubleClick += dgvEnroll_CellDoubleClick;
            // 
            // footerEnroll
            // 
            footerEnroll.BackColor = Color.FromArgb(24, 25, 33);
            footerEnroll.Controls.Add(label1);
            footerEnroll.Controls.Add(cboProgramFilter);
            footerEnroll.Controls.Add(lblShow);
            footerEnroll.Controls.Add(cboStatus);
            footerEnroll.Controls.Add(btnEnroll);
            footerEnroll.Controls.Add(btnAttendance);
            footerEnroll.Controls.Add(btnComplete);
            footerEnroll.Controls.Add(btnCancelEnroll);
            footerEnroll.Dock = DockStyle.Fill;
            footerEnroll.Location = new Point(3, 501);
            footerEnroll.Name = "footerEnroll";
            footerEnroll.Size = new Size(1198, 44);
            footerEnroll.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(244, 244, 248);
            label1.Location = new Point(984, 11);
            label1.Name = "label1";
            label1.Size = new Size(54, 25);
            label1.TabIndex = 6;
            label1.Text = "Filter";
            // 
            // cboProgramFilter
            // 
            cboProgramFilter.BackColor = Color.FromArgb(46, 47, 60);
            cboProgramFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProgramFilter.FlatStyle = FlatStyle.Flat;
            cboProgramFilter.Font = new Font("Segoe UI", 9.5F);
            cboProgramFilter.ForeColor = Color.FromArgb(244, 244, 248);
            cboProgramFilter.Items.AddRange(new object[] { "Boxing Basics", "Muscle Gain Program", "Weight Loss Program" });
            cboProgramFilter.Location = new Point(1045, 6);
            cboProgramFilter.Name = "cboProgramFilter";
            cboProgramFilter.Size = new Size(150, 33);
            cboProgramFilter.TabIndex = 7;
            cboProgramFilter.SelectedIndexChanged += cboProgramFilter_SelectedIndexChanged;
            // 
            // lblShow
            // 
            lblShow.AutoSize = true;
            lblShow.Font = new Font("Segoe UI", 9.5F);
            lblShow.ForeColor = Color.FromArgb(244, 244, 248);
            lblShow.Location = new Point(3, 13);
            lblShow.Name = "lblShow";
            lblShow.Size = new Size(58, 25);
            lblShow.TabIndex = 0;
            lblShow.Text = "Show";
            // 
            // cboStatus
            // 
            cboStatus.BackColor = Color.FromArgb(46, 47, 60);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FlatStyle = FlatStyle.Flat;
            cboStatus.Font = new Font("Segoe UI", 9.5F);
            cboStatus.ForeColor = Color.FromArgb(244, 244, 248);
            cboStatus.Items.AddRange(new object[] { "All", "Active", "Completed", "Cancelled" });
            cboStatus.Location = new Point(64, 8);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(150, 33);
            cboStatus.TabIndex = 1;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;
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
            btnEnroll.Location = new Point(218, 6);
            btnEnroll.Margin = new Padding(0, 0, 8, 0);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(221, 34);
            btnEnroll.TabIndex = 2;
            btnEnroll.Text = "+ Enroll Member";
            btnEnroll.UseVisualStyleBackColor = false;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = Color.FromArgb(46, 47, 60);
            btnAttendance.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnAttendance.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnAttendance.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAttendance.ForeColor = Color.FromArgb(244, 244, 248);
            btnAttendance.Location = new Point(447, 6);
            btnAttendance.Margin = new Padding(0, 0, 8, 0);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new Size(140, 34);
            btnAttendance.TabIndex = 3;
            btnAttendance.Text = "Attendance";
            btnAttendance.UseVisualStyleBackColor = false;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnComplete
            // 
            btnComplete.BackColor = Color.FromArgb(34, 197, 94);
            btnComplete.FlatAppearance.BorderColor = Color.FromArgb(34, 197, 94);
            btnComplete.FlatAppearance.BorderSize = 0;
            btnComplete.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 197, 94);
            btnComplete.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 222, 128);
            btnComplete.FlatStyle = FlatStyle.Flat;
            btnComplete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnComplete.ForeColor = Color.White;
            btnComplete.Kind = FitZoneGym.Controls.ButtonKind.Success;
            btnComplete.Location = new Point(595, 6);
            btnComplete.Margin = new Padding(0, 0, 8, 0);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(177, 34);
            btnComplete.TabIndex = 4;
            btnComplete.Text = "Mark Completed";
            btnComplete.UseVisualStyleBackColor = false;
            btnComplete.Click += btnComplete_Click;
            // 
            // btnCancelEnroll
            // 
            btnCancelEnroll.BackColor = Color.FromArgb(239, 68, 68);
            btnCancelEnroll.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            btnCancelEnroll.FlatAppearance.BorderSize = 0;
            btnCancelEnroll.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 68, 68);
            btnCancelEnroll.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 113, 113);
            btnCancelEnroll.FlatStyle = FlatStyle.Flat;
            btnCancelEnroll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelEnroll.ForeColor = Color.White;
            btnCancelEnroll.Kind = FitZoneGym.Controls.ButtonKind.Danger;
            btnCancelEnroll.Location = new Point(790, 8);
            btnCancelEnroll.Margin = new Padding(0, 0, 8, 0);
            btnCancelEnroll.Name = "btnCancelEnroll";
            btnCancelEnroll.Size = new Size(186, 34);
            btnCancelEnroll.TabIndex = 5;
            btnCancelEnroll.Text = "Cancel Enrollment";
            btnCancelEnroll.UseVisualStyleBackColor = false;
            btnCancelEnroll.Click += btnCancelEnroll_Click;
            // 
            // pagePrograms
            // 
            pagePrograms.BackColor = Color.FromArgb(24, 25, 33);
            pagePrograms.Controls.Add(layoutPrograms);
            pagePrograms.Location = new Point(4, 42);
            pagePrograms.Name = "pagePrograms";
            pagePrograms.Padding = new Padding(0, 10, 0, 0);
            pagePrograms.Size = new Size(1204, 558);
            pagePrograms.TabIndex = 15;
            pagePrograms.Text = "Programs";
            // 
            // layoutPrograms
            // 
            layoutPrograms.BackColor = Color.FromArgb(24, 25, 33);
            layoutPrograms.ColumnCount = 1;
            layoutPrograms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrograms.Controls.Add(dgvPrograms, 0, 0);
            layoutPrograms.Controls.Add(footerPrograms, 0, 1);
            layoutPrograms.Dock = DockStyle.Fill;
            layoutPrograms.Location = new Point(0, 10);
            layoutPrograms.Name = "layoutPrograms";
            layoutPrograms.RowCount = 2;
            layoutPrograms.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrograms.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layoutPrograms.Size = new Size(1204, 548);
            layoutPrograms.TabIndex = 16;
            // 
            // dgvPrograms
            // 
            dgvPrograms.AllowUserToAddRows = false;
            dgvPrograms.AllowUserToDeleteRows = false;
            dgvPrograms.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dgvPrograms.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvPrograms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrograms.BackgroundColor = Color.FromArgb(35, 36, 47);
            dgvPrograms.BorderStyle = BorderStyle.None;
            dgvPrograms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPrograms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvPrograms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvPrograms.ColumnHeadersHeight = 38;
            dgvPrograms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(244, 244, 248);
            dataGridViewCellStyle6.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvPrograms.DefaultCellStyle = dataGridViewCellStyle6;
            dgvPrograms.Dock = DockStyle.Fill;
            dgvPrograms.EnableHeadersVisualStyles = false;
            dgvPrograms.Font = new Font("Segoe UI", 9.5F);
            dgvPrograms.GridColor = Color.FromArgb(48, 50, 64);
            dgvPrograms.Location = new Point(3, 3);
            dgvPrograms.MultiSelect = false;
            dgvPrograms.Name = "dgvPrograms";
            dgvPrograms.ReadOnly = true;
            dgvPrograms.RowHeadersVisible = false;
            dgvPrograms.RowHeadersWidth = 62;
            dgvPrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrograms.Size = new Size(1198, 492);
            dgvPrograms.TabIndex = 14;
            dgvPrograms.CellDoubleClick += dgvPrograms_CellDoubleClick;
            dgvPrograms.SelectionChanged += dgvPrograms_SelectionChanged;
            // 
            // footerPrograms
            // 
            footerPrograms.BackColor = Color.FromArgb(24, 25, 33);
            footerPrograms.Controls.Add(btnProgAdd);
            footerPrograms.Controls.Add(btnProgEdit);
            footerPrograms.Controls.Add(btnProgToggle);
            footerPrograms.Controls.Add(btnWeeks);
            footerPrograms.Dock = DockStyle.Fill;
            footerPrograms.Location = new Point(3, 501);
            footerPrograms.Name = "footerPrograms";
            footerPrograms.Size = new Size(1198, 44);
            footerPrograms.TabIndex = 17;
            // 
            // btnProgAdd
            // 
            btnProgAdd.BackColor = Color.FromArgb(255, 106, 0);
            btnProgAdd.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnProgAdd.FlatAppearance.BorderSize = 0;
            btnProgAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnProgAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnProgAdd.FlatStyle = FlatStyle.Flat;
            btnProgAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnProgAdd.ForeColor = Color.White;
            btnProgAdd.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnProgAdd.Location = new Point(0, 8);
            btnProgAdd.Margin = new Padding(0, 0, 8, 0);
            btnProgAdd.Name = "btnProgAdd";
            btnProgAdd.Size = new Size(150, 34);
            btnProgAdd.TabIndex = 10;
            btnProgAdd.Text = "+ Add Program";
            btnProgAdd.UseVisualStyleBackColor = false;
            btnProgAdd.Click += btnProgAdd_Click;
            // 
            // btnProgEdit
            // 
            btnProgEdit.BackColor = Color.FromArgb(46, 47, 60);
            btnProgEdit.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnProgEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnProgEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnProgEdit.FlatStyle = FlatStyle.Flat;
            btnProgEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnProgEdit.ForeColor = Color.FromArgb(244, 244, 248);
            btnProgEdit.Location = new Point(160, 8);
            btnProgEdit.Margin = new Padding(0, 0, 8, 0);
            btnProgEdit.Name = "btnProgEdit";
            btnProgEdit.Size = new Size(100, 34);
            btnProgEdit.TabIndex = 11;
            btnProgEdit.Text = "Edit";
            btnProgEdit.UseVisualStyleBackColor = false;
            btnProgEdit.Click += btnProgEdit_Click;
            // 
            // btnProgToggle
            // 
            btnProgToggle.BackColor = Color.FromArgb(46, 47, 60);
            btnProgToggle.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnProgToggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnProgToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnProgToggle.FlatStyle = FlatStyle.Flat;
            btnProgToggle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnProgToggle.ForeColor = Color.FromArgb(244, 244, 248);
            btnProgToggle.Location = new Point(270, 8);
            btnProgToggle.Margin = new Padding(0, 0, 8, 0);
            btnProgToggle.Name = "btnProgToggle";
            btnProgToggle.Size = new Size(130, 34);
            btnProgToggle.TabIndex = 12;
            btnProgToggle.Text = "Deactivate";
            btnProgToggle.UseVisualStyleBackColor = false;
            btnProgToggle.Click += btnProgToggle_Click;
            // 
            // btnWeeks
            // 
            btnWeeks.BackColor = Color.FromArgb(34, 197, 94);
            btnWeeks.FlatAppearance.BorderColor = Color.FromArgb(34, 197, 94);
            btnWeeks.FlatAppearance.BorderSize = 0;
            btnWeeks.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 197, 94);
            btnWeeks.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 222, 128);
            btnWeeks.FlatStyle = FlatStyle.Flat;
            btnWeeks.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnWeeks.ForeColor = Color.White;
            btnWeeks.Kind = FitZoneGym.Controls.ButtonKind.Success;
            btnWeeks.Location = new Point(410, 8);
            btnWeeks.Margin = new Padding(0, 0, 8, 0);
            btnWeeks.Name = "btnWeeks";
            btnWeeks.Size = new Size(140, 34);
            btnWeeks.TabIndex = 13;
            btnWeeks.Text = "Weekly Plan";
            btnWeeks.UseVisualStyleBackColor = false;
            btnWeeks.Click += btnWeeks_Click;
            // 
            // pageSchedules
            // 
            pageSchedules.BackColor = Color.FromArgb(24, 25, 33);
            pageSchedules.Controls.Add(layoutSchedules);
            pageSchedules.Location = new Point(4, 42);
            pageSchedules.Name = "pageSchedules";
            pageSchedules.Padding = new Padding(0, 10, 0, 0);
            pageSchedules.Size = new Size(1204, 558);
            pageSchedules.TabIndex = 22;
            pageSchedules.Text = "Schedules";
            // 
            // layoutSchedules
            // 
            layoutSchedules.BackColor = Color.FromArgb(24, 25, 33);
            layoutSchedules.ColumnCount = 1;
            layoutSchedules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutSchedules.Controls.Add(dgvSchedules, 0, 0);
            layoutSchedules.Controls.Add(footerSchedules, 0, 1);
            layoutSchedules.Dock = DockStyle.Fill;
            layoutSchedules.Location = new Point(0, 10);
            layoutSchedules.Name = "layoutSchedules";
            layoutSchedules.RowCount = 2;
            layoutSchedules.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutSchedules.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layoutSchedules.Size = new Size(1204, 548);
            layoutSchedules.TabIndex = 23;
            // 
            // dgvSchedules
            // 
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.AllowUserToDeleteRows = false;
            dgvSchedules.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dgvSchedules.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.BackgroundColor = Color.FromArgb(35, 36, 47);
            dgvSchedules.BorderStyle = BorderStyle.None;
            dgvSchedules.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSchedules.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle8.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvSchedules.ColumnHeadersHeight = 38;
            dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(244, 244, 248);
            dataGridViewCellStyle9.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvSchedules.DefaultCellStyle = dataGridViewCellStyle9;
            dgvSchedules.Dock = DockStyle.Fill;
            dgvSchedules.EnableHeadersVisualStyles = false;
            dgvSchedules.Font = new Font("Segoe UI", 9.5F);
            dgvSchedules.GridColor = Color.FromArgb(48, 50, 64);
            dgvSchedules.Location = new Point(3, 3);
            dgvSchedules.MultiSelect = false;
            dgvSchedules.Name = "dgvSchedules";
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.RowHeadersWidth = 62;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.Size = new Size(1198, 492);
            dgvSchedules.TabIndex = 21;
            dgvSchedules.CellDoubleClick += dgvSchedules_CellDoubleClick;
            // 
            // footerSchedules
            // 
            footerSchedules.BackColor = Color.FromArgb(24, 25, 33);
            footerSchedules.Controls.Add(btnSchedAdd);
            footerSchedules.Controls.Add(btnSchedEdit);
            footerSchedules.Controls.Add(btnSchedDelete);
            footerSchedules.Dock = DockStyle.Fill;
            footerSchedules.Location = new Point(3, 501);
            footerSchedules.Name = "footerSchedules";
            footerSchedules.Size = new Size(1198, 44);
            footerSchedules.TabIndex = 24;
            // 
            // btnSchedAdd
            // 
            btnSchedAdd.BackColor = Color.FromArgb(255, 106, 0);
            btnSchedAdd.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnSchedAdd.FlatAppearance.BorderSize = 0;
            btnSchedAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnSchedAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnSchedAdd.FlatStyle = FlatStyle.Flat;
            btnSchedAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSchedAdd.ForeColor = Color.White;
            btnSchedAdd.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnSchedAdd.Location = new Point(0, 8);
            btnSchedAdd.Margin = new Padding(0, 0, 8, 0);
            btnSchedAdd.Name = "btnSchedAdd";
            btnSchedAdd.Size = new Size(160, 34);
            btnSchedAdd.TabIndex = 18;
            btnSchedAdd.Text = "+ Add Schedule";
            btnSchedAdd.UseVisualStyleBackColor = false;
            btnSchedAdd.Click += btnSchedAdd_Click;
            // 
            // btnSchedEdit
            // 
            btnSchedEdit.BackColor = Color.FromArgb(46, 47, 60);
            btnSchedEdit.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnSchedEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnSchedEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnSchedEdit.FlatStyle = FlatStyle.Flat;
            btnSchedEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSchedEdit.ForeColor = Color.FromArgb(244, 244, 248);
            btnSchedEdit.Location = new Point(170, 8);
            btnSchedEdit.Margin = new Padding(0, 0, 8, 0);
            btnSchedEdit.Name = "btnSchedEdit";
            btnSchedEdit.Size = new Size(100, 34);
            btnSchedEdit.TabIndex = 19;
            btnSchedEdit.Text = "Edit";
            btnSchedEdit.UseVisualStyleBackColor = false;
            btnSchedEdit.Click += btnSchedEdit_Click;
            // 
            // btnSchedDelete
            // 
            btnSchedDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnSchedDelete.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            btnSchedDelete.FlatAppearance.BorderSize = 0;
            btnSchedDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 68, 68);
            btnSchedDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 113, 113);
            btnSchedDelete.FlatStyle = FlatStyle.Flat;
            btnSchedDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSchedDelete.ForeColor = Color.White;
            btnSchedDelete.Kind = FitZoneGym.Controls.ButtonKind.Danger;
            btnSchedDelete.Location = new Point(280, 8);
            btnSchedDelete.Margin = new Padding(0, 0, 8, 0);
            btnSchedDelete.Name = "btnSchedDelete";
            btnSchedDelete.Size = new Size(100, 34);
            btnSchedDelete.TabIndex = 20;
            btnSchedDelete.Text = "Delete";
            btnSchedDelete.UseVisualStyleBackColor = false;
            btnSchedDelete.Click += btnSchedDelete_Click;
            // 
            // pageCoaches
            // 
            pageCoaches.BackColor = Color.FromArgb(24, 25, 33);
            pageCoaches.Controls.Add(layoutCoaches);
            pageCoaches.Location = new Point(4, 42);
            pageCoaches.Name = "pageCoaches";
            pageCoaches.Padding = new Padding(0, 10, 0, 0);
            pageCoaches.Size = new Size(1204, 558);
            pageCoaches.TabIndex = 29;
            pageCoaches.Text = "Coaches";
            // 
            // layoutCoaches
            // 
            layoutCoaches.BackColor = Color.FromArgb(24, 25, 33);
            layoutCoaches.ColumnCount = 1;
            layoutCoaches.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCoaches.Controls.Add(dgvCoaches, 0, 0);
            layoutCoaches.Controls.Add(footerCoaches, 0, 1);
            layoutCoaches.Dock = DockStyle.Fill;
            layoutCoaches.Location = new Point(0, 10);
            layoutCoaches.Name = "layoutCoaches";
            layoutCoaches.RowCount = 2;
            layoutCoaches.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutCoaches.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layoutCoaches.Size = new Size(1204, 548);
            layoutCoaches.TabIndex = 30;
            // 
            // dgvCoaches
            // 
            dgvCoaches.AllowUserToAddRows = false;
            dgvCoaches.AllowUserToDeleteRows = false;
            dgvCoaches.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dgvCoaches.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvCoaches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCoaches.BackgroundColor = Color.FromArgb(35, 36, 47);
            dgvCoaches.BorderStyle = BorderStyle.None;
            dgvCoaches.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCoaches.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle11.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle11.SelectionForeColor = Color.FromArgb(152, 155, 172);
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            dgvCoaches.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvCoaches.ColumnHeadersHeight = 38;
            dgvCoaches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(35, 36, 47);
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(244, 244, 248);
            dataGridViewCellStyle12.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(95, 55, 34);
            dataGridViewCellStyle12.SelectionForeColor = Color.White;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvCoaches.DefaultCellStyle = dataGridViewCellStyle12;
            dgvCoaches.Dock = DockStyle.Fill;
            dgvCoaches.EnableHeadersVisualStyles = false;
            dgvCoaches.Font = new Font("Segoe UI", 9.5F);
            dgvCoaches.GridColor = Color.FromArgb(48, 50, 64);
            dgvCoaches.Location = new Point(3, 3);
            dgvCoaches.MultiSelect = false;
            dgvCoaches.Name = "dgvCoaches";
            dgvCoaches.ReadOnly = true;
            dgvCoaches.RowHeadersVisible = false;
            dgvCoaches.RowHeadersWidth = 62;
            dgvCoaches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCoaches.Size = new Size(1198, 492);
            dgvCoaches.TabIndex = 28;
            dgvCoaches.CellDoubleClick += dgvCoaches_CellDoubleClick;
            dgvCoaches.SelectionChanged += dgvCoaches_SelectionChanged;
            // 
            // footerCoaches
            // 
            footerCoaches.BackColor = Color.FromArgb(24, 25, 33);
            footerCoaches.Controls.Add(btnCoachAdd);
            footerCoaches.Controls.Add(btnCoachEdit);
            footerCoaches.Controls.Add(btnCoachToggle);
            footerCoaches.Dock = DockStyle.Fill;
            footerCoaches.Location = new Point(3, 501);
            footerCoaches.Name = "footerCoaches";
            footerCoaches.Size = new Size(1198, 44);
            footerCoaches.TabIndex = 31;
            // 
            // btnCoachAdd
            // 
            btnCoachAdd.BackColor = Color.FromArgb(255, 106, 0);
            btnCoachAdd.FlatAppearance.BorderColor = Color.FromArgb(255, 106, 0);
            btnCoachAdd.FlatAppearance.BorderSize = 0;
            btnCoachAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 106, 0);
            btnCoachAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 136, 56);
            btnCoachAdd.FlatStyle = FlatStyle.Flat;
            btnCoachAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCoachAdd.ForeColor = Color.White;
            btnCoachAdd.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnCoachAdd.Location = new Point(0, 8);
            btnCoachAdd.Margin = new Padding(0, 0, 8, 0);
            btnCoachAdd.Name = "btnCoachAdd";
            btnCoachAdd.Size = new Size(140, 34);
            btnCoachAdd.TabIndex = 25;
            btnCoachAdd.Text = "+ Add Coach";
            btnCoachAdd.UseVisualStyleBackColor = false;
            btnCoachAdd.Click += btnCoachAdd_Click;
            // 
            // btnCoachEdit
            // 
            btnCoachEdit.BackColor = Color.FromArgb(46, 47, 60);
            btnCoachEdit.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnCoachEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnCoachEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnCoachEdit.FlatStyle = FlatStyle.Flat;
            btnCoachEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCoachEdit.ForeColor = Color.FromArgb(244, 244, 248);
            btnCoachEdit.Location = new Point(150, 8);
            btnCoachEdit.Margin = new Padding(0, 0, 8, 0);
            btnCoachEdit.Name = "btnCoachEdit";
            btnCoachEdit.Size = new Size(100, 34);
            btnCoachEdit.TabIndex = 26;
            btnCoachEdit.Text = "Edit";
            btnCoachEdit.UseVisualStyleBackColor = false;
            btnCoachEdit.Click += btnCoachEdit_Click;
            // 
            // btnCoachToggle
            // 
            btnCoachToggle.BackColor = Color.FromArgb(46, 47, 60);
            btnCoachToggle.FlatAppearance.BorderColor = Color.FromArgb(58, 60, 76);
            btnCoachToggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 47, 60);
            btnCoachToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 47, 60);
            btnCoachToggle.FlatStyle = FlatStyle.Flat;
            btnCoachToggle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCoachToggle.ForeColor = Color.FromArgb(244, 244, 248);
            btnCoachToggle.Location = new Point(260, 8);
            btnCoachToggle.Margin = new Padding(0, 0, 8, 0);
            btnCoachToggle.Name = "btnCoachToggle";
            btnCoachToggle.Size = new Size(130, 34);
            btnCoachToggle.TabIndex = 27;
            btnCoachToggle.Text = "Deactivate";
            btnCoachToggle.UseVisualStyleBackColor = false;
            btnCoachToggle.Click += btnCoachToggle_Click;
            // 
            // ProgramsForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            ClientSize = new Size(1494, 760);
            Name = "ProgramsForm";
            PageTitle = "Programs and Coaching";
            Text = "GYMORA - Programs and Coaching";
            contentPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            tabs.ResumeLayout(false);
            pageEnroll.ResumeLayout(false);
            layoutEnroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEnroll).EndInit();
            footerEnroll.ResumeLayout(false);
            footerEnroll.PerformLayout();
            pagePrograms.ResumeLayout(false);
            layoutPrograms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).EndInit();
            footerPrograms.ResumeLayout(false);
            pageSchedules.ResumeLayout(false);
            layoutSchedules.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
            footerSchedules.ResumeLayout(false);
            pageCoaches.ResumeLayout(false);
            layoutCoaches.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCoaches).EndInit();
            footerCoaches.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FitZoneGym.Controls.ThemedTabControl tabs;
        private System.Windows.Forms.TabPage pageEnroll;
        private System.Windows.Forms.TableLayoutPanel layoutEnroll;
        private FitZoneGym.Controls.ThemedGrid dgvEnroll;
        private System.Windows.Forms.Panel footerEnroll;
        private System.Windows.Forms.Label lblShow;
        private System.Windows.Forms.ComboBox cboStatus;
        private FitZoneGym.Controls.ThemedButton btnEnroll;
        private FitZoneGym.Controls.ThemedButton btnAttendance;
        private FitZoneGym.Controls.ThemedButton btnComplete;
        private FitZoneGym.Controls.ThemedButton btnCancelEnroll;
        private System.Windows.Forms.TabPage pagePrograms;
        private System.Windows.Forms.TableLayoutPanel layoutPrograms;
        private FitZoneGym.Controls.ThemedGrid dgvPrograms;
        private System.Windows.Forms.Panel footerPrograms;
        private FitZoneGym.Controls.ThemedButton btnProgAdd;
        private FitZoneGym.Controls.ThemedButton btnProgEdit;
        private FitZoneGym.Controls.ThemedButton btnProgToggle;
        private FitZoneGym.Controls.ThemedButton btnWeeks;
        private System.Windows.Forms.TabPage pageSchedules;
        private System.Windows.Forms.TableLayoutPanel layoutSchedules;
        private FitZoneGym.Controls.ThemedGrid dgvSchedules;
        private System.Windows.Forms.Panel footerSchedules;
        private FitZoneGym.Controls.ThemedButton btnSchedAdd;
        private FitZoneGym.Controls.ThemedButton btnSchedEdit;
        private FitZoneGym.Controls.ThemedButton btnSchedDelete;
        private System.Windows.Forms.TabPage pageCoaches;
        private System.Windows.Forms.TableLayoutPanel layoutCoaches;
        private FitZoneGym.Controls.ThemedGrid dgvCoaches;
        private System.Windows.Forms.Panel footerCoaches;
        private FitZoneGym.Controls.ThemedButton btnCoachAdd;
        private FitZoneGym.Controls.ThemedButton btnCoachEdit;
        private FitZoneGym.Controls.ThemedButton btnCoachToggle;
        private Label label1;
        private ComboBox cboProgramFilter;
    }
}
