using System.Globalization;
using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class ScheduleEditForm : Form
    {
        private readonly ProgramSchedule _sched;
        private readonly InputGuard _guard;

        public ScheduleEditForm() : this(null) { }

        public ScheduleEditForm(ProgramSchedule sched)
        {
            InitializeComponent();
            _sched = sched ?? new ProgramSchedule();
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .Required(cboProgram, "Program")
                .Required(cboCoach, "Coach")
                .Required(cboDay, "Day")
                .Number(numSlots, "Slots");

            Text = sched == null ? "Add Schedule" : "Edit Schedule";

            cboProgram.DisplayMember = "ProgramName";
            cboProgram.ValueMember = "ProgramID";
            cboProgram.DataSource = ProgramService.List(sched == null);
            cboCoach.DisplayMember = "FullName";
            cboCoach.ValueMember = "CoachID";
            cboCoach.DataSource = CoachService.List(sched == null);
            cboDay.SelectedIndex = 0;
            dtpStart.Value = DateTime.Today.AddHours(8);
            dtpEnd.Value = DateTime.Today.AddHours(9);

            if (sched != null)
            {
                cboProgram.SelectedValue = sched.ProgramId;
                cboCoach.SelectedValue = sched.CoachId;
                cboDay.SelectedItem = sched.Day;
                dtpStart.Value = DateTime.ParseExact(sched.StartTime, "HH:mm", CultureInfo.InvariantCulture);
                dtpEnd.Value = DateTime.ParseExact(sched.EndTime, "HH:mm", CultureInfo.InvariantCulture);
                numSlots.Value = Math.Min(200, Math.Max(1, sched.MaxSlots));
            }
        }

        private static int IdOf(ComboBox c) => c.SelectedValue == null ? 0 : Convert.ToInt32(c.SelectedValue);

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            if (dtpEnd.Value.TimeOfDay <= dtpStart.Value.TimeOfDay)
            {
                dtpEnd.Focus();
                InputGuard.Warn(dtpEnd, "End time must be later than the start time.");
                return;
            }
            _sched.ProgramId = IdOf(cboProgram);
            _sched.CoachId = IdOf(cboCoach);
            _sched.Day = Convert.ToString(cboDay.SelectedItem);
            _sched.StartTime = dtpStart.Value.ToString("HH:mm", CultureInfo.InvariantCulture);
            _sched.EndTime = dtpEnd.Value.ToString("HH:mm", CultureInfo.InvariantCulture);
            _sched.MaxSlots = (int)numSlots.Value;
            if (Ui.Run(() => ProgramService.SaveSchedule(_sched))) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
