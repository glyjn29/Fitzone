using FitZoneGym.Data;
using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class AttendanceForm : Form
    {
        private readonly int _enrollmentId;

        private InputGuard _guard;

        public AttendanceForm() : this(0, "", "", false) { }

        public AttendanceForm(int enrollmentId, string memberName, string programName, bool canEdit)
        {
            InitializeComponent();
            _enrollmentId = enrollmentId;
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .Required(cboStatus, "Status")
                .Text(txtNotes, "Notes", false, 200);
            lblInfo.Text = memberName + "  -  " + programName;
            dtpDate.Value = DateTime.Today;
            dtpDate.MaxDate = DateTime.Today;
            cboStatus.SelectedIndex = 0;
            lblDate.Visible = canEdit;
            dtpDate.Visible = canEdit;
            lblStatus.Visible = canEdit;
            cboStatus.Visible = canEdit;
            lblNotes.Visible = canEdit;
            txtNotes.Visible = canEdit;
            btnRecord.Enabled = canEdit;
            btnRemove.Enabled = canEdit;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Ui.IsDesignTime) return;
            LoadData();
        }

        private void LoadData()
        {
            Ui.Run(() =>
            {
                var t = EnrollmentService.Attendance(_enrollmentId);
                int present = t.Select("Status = 'Present'").Length;
                lblSummary.Text = "Present: " + present + "     Absent: " + (t.Rows.Count - present);
                Ui.Bind(dgvAttendance, t, new[] { "AttendanceID" }, null, new[] { "SessionDate" });
                dgvAttendance.Columns["SessionDate"].HeaderText = "Session date";
                dgvAttendance.Columns["Status"].FillWeight = 30;
                dgvAttendance.Columns["Notes"].FillWeight = 100;
                dgvAttendance.Columns["SessionDate"].FillWeight = 40;
            });
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            if (!Ui.Run(() => EnrollmentService.Mark(_enrollmentId, dtpDate.Value.Date, Convert.ToString(cboStatus.SelectedItem), txtNotes.Text))) return;
            txtNotes.Clear();
            LoadData();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.CurrentRow == null) { Ui.Info("Select a session first."); return; }
            int id = Db.I(dgvAttendance.CurrentRow.Cells["AttendanceID"].Value);
            if (!Ui.Confirm("Remove this attendance record?")) return;
            if (Ui.Run(() => EnrollmentService.RemoveAttendance(id))) LoadData();
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {

        }
    }
}