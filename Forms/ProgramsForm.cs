using System.Data;
using FitZoneGym.Data;
using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class ProgramsForm : ShellForm
    {
        private bool _canManage;
        private bool _canEnroll;
        private bool _loaded; private bool _binding;

        protected override string NavKey { get { return "programs"; } }

        public ProgramsForm()
        {
            InitializeComponent();
            if (Ui.IsDesignTime) return;

            _canManage = Session.Current.Can(Perm.ManagePrograms);
            _canEnroll = Session.Current.Can(Perm.EnrollPrograms);

            btnEnroll.Enabled = _canEnroll;
            btnComplete.Enabled = _canEnroll;
            btnCancelEnroll.Enabled = _canEnroll;

            btnProgAdd.Enabled = _canManage;
            btnProgEdit.Enabled = _canManage;
            btnProgToggle.Enabled = _canManage;
            btnSchedAdd.Enabled = _canManage;
            btnSchedEdit.Enabled = _canManage;
            btnSchedDelete.Enabled = _canManage;
            btnCoachAdd.Enabled = _canManage;
            btnCoachEdit.Enabled = _canManage;
            btnCoachToggle.Enabled = _canManage;
        }
        

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Ui.IsDesignTime) return;
            cboStatus.SelectedIndex = 0;
            _loaded = true;
            ReloadAll();
        }

        private static int? SelectedId(DataGridView g, string column) =>
            g.CurrentRow == null ? (int?)null : Db.I(g.CurrentRow.Cells[column].Value);

        private static string CellText(DataGridView g, string column) =>
            g.CurrentRow == null || !g.Columns.Contains(column) ? "" : Db.S(g.CurrentRow.Cells[column].Value);

        private static void Header(DataGridView g, string column, string text)
        {
            if (g.Columns.Contains(column)) g.Columns[column].HeaderText = text;
        }

        private void ReloadAll()
        {
            Ui.Run(() =>
            {
                LoadProgramFilter();
                LoadEnrollments();
                LoadPrograms();
                LoadSchedules();
                LoadCoaches();
                UpdateToggleTexts();
                
            });
        }
        private void LoadProgramFilter()
        {
            var t = new DataTable();
            t.Columns.Add("ProgramID", typeof(int));
            t.Columns.Add("ProgramName", typeof(string));
            t.Rows.Add(0, "All programs");
            foreach (DataRow r in ProgramService.List(false).Rows)
                t.Rows.Add(Db.I(r["ProgramID"]), Db.S(r["ProgramName"]));

            int previous = cboProgramFilter.SelectedValue is int id ? id : 0;
            _binding = true;
            cboProgramFilter.DisplayMember = "ProgramName";
            cboProgramFilter.ValueMember = "ProgramID";
            cboProgramFilter.DataSource = t;
            cboProgramFilter.SelectedValue = previous;
            _binding = false;
        }

        private void UpdateToggleTexts()
        {
            if (dgvPrograms.CurrentRow != null)
                btnProgToggle.Text = CellText(dgvPrograms, "Status") == "Active" ? "Deactivate" : "Activate";
            if (dgvCoaches.CurrentRow != null)
                btnCoachToggle.Text = CellText(dgvCoaches, "Status") == "Active" ? "Deactivate" : "Activate";
        }
        private static void FitColumns(DataGridView g)
        {
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            var headerFont = g.ColumnHeadersDefaultCellStyle.Font ?? g.Font;
            var cellFont = g.DefaultCellStyle.Font ?? g.Font;

            foreach (DataGridViewColumn c in g.Columns)
            {
                if (!c.Visible) continue;

                int width = TextRenderer.MeasureText(c.HeaderText, headerFont).Width + 36;

                int rows = Math.Min(g.Rows.Count, 100);
                for (int i = 0; i < rows; i++)
                {
                    string text = Convert.ToString(g.Rows[i].Cells[c.Index].FormattedValue);
                    width = Math.Max(width, TextRenderer.MeasureText(text, cellFont).Width + 24);
                }

                c.MinimumWidth = width;
                c.FillWeight = width;
            }
        }

        private void LoadEnrollments()
        {
            int programId = cboProgramFilter.SelectedValue is int id ? id : 0;
            var t = EnrollmentService.List(Convert.ToString(cboStatus.SelectedItem), programId == 0 ? (int?)null : programId);
            Ui.Bind(dgvEnroll, t, new[] { "EnrollmentID" }, null, new[] { "StartDate", "EndDate" });

            Header(dgvEnroll, "MemberID", "Member ID");
            Header(dgvEnroll, "MemberName", "Member");
            Header(dgvEnroll, "ProgramName", "Program");
            Header(dgvEnroll, "CoachName", "Coach");
            Header(dgvEnroll, "StartDate", "Start");
            Header(dgvEnroll, "EndDate", "End");
            Header(dgvEnroll, "InvoiceNo", "Invoice");
            Header(dgvEnroll, "InvoiceStatus", "Invoice status");
            Header(dgvEnroll, "Attended", "Sessions attended");

            FitColumns(dgvEnroll);
        }

        private static void Weight(DataGridView g, string column, float weight)
        {
            if (g.Columns.Contains(column)) g.Columns[column].FillWeight = weight;
        }

        private void LoadPrograms()
        {
            var t = ProgramService.List(false);
            t.Columns.Add("Status", typeof(string));
            foreach (DataRow r in t.Rows) r["Status"] = Db.I(r["IsActive"]) == 1 ? "Active" : "Inactive";
            Ui.Bind(dgvPrograms, t, new[] { "ProgramID", "IsActive" }, new[] { "Fee" });
            Header(dgvPrograms, "ProgramName", "Program");
            Header(dgvPrograms, "DurationWeeks", "Weeks");
            Header(dgvPrograms, "MaxSlots", "Max slots");
            Header(dgvPrograms, "Enrolled", "Enrolled now");
        }

        private void LoadSchedules()
        {
            var t = ProgramService.Schedules();
            Ui.Bind(dgvSchedules, t, new[] { "ScheduleID", "ProgramID", "CoachID" });
            Header(dgvSchedules, "ProgramName", "Program");
            Header(dgvSchedules, "CoachName", "Coach");
            Header(dgvSchedules, "DayOfWeek", "Day");
            Header(dgvSchedules, "StartTime", "Start");
            Header(dgvSchedules, "EndTime", "End");
            Header(dgvSchedules, "MaxSlots", "Max slots");
            Header(dgvSchedules, "Enrolled", "Enrolled now");
        }

        private void LoadCoaches()
        {
            var t = CoachService.List(false);
            t.Columns.Add("Status", typeof(string));
            foreach (DataRow r in t.Rows) r["Status"] = Db.I(r["IsActive"]) == 1 ? "Active" : "Inactive";
            Ui.Bind(dgvCoaches, t, new[] { "CoachID", "IsActive" });
            Header(dgvCoaches, "FullName", "Coach");
            Header(dgvCoaches, "ContactNumber", "Contact");
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loaded) Ui.Run(LoadEnrollments);
        }

        private void dgvEnroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnAttendance_Click(sender, e);
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            using (var f = new EnrollForm())
                if (f.ShowDialog(this) == DialogResult.OK) ReloadAll();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvEnroll, "EnrollmentID");
            if (id == null) { Ui.Info("Select an enrollment first."); return; }
            bool editable = _canEnroll && CellText(dgvEnroll, "Status") == "Active";
            using (var f = new AttendanceForm(id.Value, CellText(dgvEnroll, "MemberName"), CellText(dgvEnroll, "ProgramName"), editable))
                f.ShowDialog(this);
            ReloadAll();
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvEnroll, "EnrollmentID");
            if (id == null) { Ui.Info("Select an enrollment first."); return; }
            if (!Ui.Confirm("Mark this enrollment as completed?")) return;
            if (Ui.Run(() => EnrollmentService.Complete(id.Value))) ReloadAll();
        }

        private void btnCancelEnroll_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvEnroll, "EnrollmentID");
            if (id == null) { Ui.Info("Select an enrollment first."); return; }
            string reason = Ui.Prompt("Cancel enrollment", "Reason for cancelling this enrollment:");
            if (string.IsNullOrWhiteSpace(reason)) return;

            bool voided = false;
            if (!Ui.Run(() => voided = EnrollmentService.Cancel(id.Value, reason))) return;
            Ui.Info(voided
                ? "Enrollment cancelled. The unpaid invoice was voided."
                : "Enrollment cancelled. The invoice already has payments, so it was kept.");
            ReloadAll();
        }

        private void EditProgram(GymProgram program)
        {
            using (var f = new ProgramEditForm(program))
                if (f.ShowDialog(this) == DialogResult.OK) ReloadAll();
        }

        private void dgvPrograms_SelectionChanged(object sender, EventArgs e) => UpdateToggleTexts();

        private void dgvPrograms_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _canManage) btnProgEdit_Click(sender, e);
        }

        private void btnProgAdd_Click(object sender, EventArgs e) => EditProgram(null);

        private void btnProgEdit_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvPrograms, "ProgramID");
            if (id == null) { Ui.Info("Select a program first."); return; }
            var p = ProgramService.Get(id.Value);
            if (p != null) EditProgram(p);
        }

        private void btnProgToggle_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvPrograms, "ProgramID");
            if (id == null) { Ui.Info("Select a program first."); return; }
            bool makeActive = CellText(dgvPrograms, "Status") != "Active";
            if (Ui.Run(() => ProgramService.SetActive(id.Value, makeActive))) ReloadAll();
        }

        private void btnWeeks_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvPrograms, "ProgramID");
            if (id == null) { Ui.Info("Select a program first."); return; }
            using (var f = new ProgramWeeksForm(id.Value, CellText(dgvPrograms, "ProgramName"), _canManage))
                f.ShowDialog(this);
        }

        private void EditSchedule(ProgramSchedule sched)
        {
            using (var f = new ScheduleEditForm(sched))
                if (f.ShowDialog(this) == DialogResult.OK) ReloadAll();
        }

        private void dgvSchedules_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _canManage) btnSchedEdit_Click(sender, e);
        }

        private void btnSchedAdd_Click(object sender, EventArgs e) => EditSchedule(null);

        private void btnSchedEdit_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvSchedules, "ScheduleID");
            if (id == null) { Ui.Info("Select a schedule first."); return; }
            var x = ProgramService.GetSchedule(id.Value);
            if (x != null) EditSchedule(x);
        }

        private void btnSchedDelete_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvSchedules, "ScheduleID");
            if (id == null) { Ui.Info("Select a schedule first."); return; }
            if (!Ui.Confirm("Delete this schedule?")) return;
            if (Ui.Run(() => ProgramService.DeleteSchedule(id.Value))) ReloadAll();
        }

        private void EditCoach(Coach coach)
        {
            using (var f = new CoachEditForm(coach))
                if (f.ShowDialog(this) == DialogResult.OK) ReloadAll();
        }

        private void dgvCoaches_SelectionChanged(object sender, EventArgs e) => UpdateToggleTexts();

        private void dgvCoaches_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _canManage) btnCoachEdit_Click(sender, e);
        }

        private void btnCoachAdd_Click(object sender, EventArgs e) => EditCoach(null);

        private void btnCoachEdit_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvCoaches, "CoachID");
            if (id == null) { Ui.Info("Select a coach first."); return; }
            var c = CoachService.Get(id.Value);
            if (c != null) EditCoach(c);
        }

        private void btnCoachToggle_Click(object sender, EventArgs e)
        {
            int? id = SelectedId(dgvCoaches, "CoachID");
            if (id == null) { Ui.Info("Select a coach first."); return; }
            bool makeActive = CellText(dgvCoaches, "Status") != "Active";
            if (Ui.Run(() => CoachService.SetActive(id.Value, makeActive))) ReloadAll();
        }

        private void dgvEnroll_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboProgramFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loaded && !_binding) Ui.Run(LoadEnrollments);
        }
    }
}
