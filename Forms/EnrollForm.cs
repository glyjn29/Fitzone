using System.Data;
using FitZoneGym.Data;
using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class EnrollForm : Form
    {
        private DataTable _programs = new DataTable();
        private DataTable _schedules = new DataTable();

        private readonly InputGuard _guard;

        public EnrollForm()
        {
            InitializeComponent();
            if (Ui.IsDesignTime) return;

            dtpStart.MinDate = DateTime.Today;
            _guard = new InputGuard(this)
                .Required(cboProgram, "Program")
                .Required(cboSchedule, "Schedule")
                .NotInPast(dtpStart, "Start date")
                .Number(numDiscount, "Discount");
            _programs = ProgramService.List(true);
            foreach (DataRow r in _programs.Rows)
                cboProgram.Items.Add(Db.S(r["ProgramName"]) + "  -  " + Db.I(r["DurationWeeks"]) + " wk(s)  -  " + Ui.Money(Db.ToDec(r["Fee"])));
            if (cboProgram.Items.Count > 0) cboProgram.SelectedIndex = 0;
            else UpdateSummary();
        }

        private DataRow CurrentProgram() =>
            cboProgram.SelectedIndex >= 0 && cboProgram.SelectedIndex < _programs.Rows.Count ? _programs.Rows[cboProgram.SelectedIndex] : null;

        private DataRow CurrentSchedule() =>
            cboSchedule.SelectedIndex >= 0 && cboSchedule.SelectedIndex < _schedules.Rows.Count ? _schedules.Rows[cboSchedule.SelectedIndex] : null;

        private void LoadSchedules()
        {
            cboSchedule.Items.Clear();
            _schedules = new DataTable();
            var prog = CurrentProgram();
            if (prog == null) return;

            Ui.Run(() =>
            {
                _schedules = EnrollmentService.OpenSchedules(Db.I(prog["ProgramID"]));
                foreach (DataRow r in _schedules.Rows)
                {
                    int left = Db.I(r["SlotsLeft"]);
                    cboSchedule.Items.Add(Db.S(r["DayOfWeek"]) + " " + Db.S(r["StartTime"]) + "-" + Db.S(r["EndTime"]) +
                        "  -  Coach " + Db.S(r["CoachName"]) + "  -  " + (left > 0 ? left + " slot(s) left" : "FULL"));
                }
            });
            if (cboSchedule.Items.Count > 0) cboSchedule.SelectedIndex = 0;
        }

        private void UpdateSummary()
        {
            var prog = CurrentProgram();
            if (prog == null) { lblSummary.Text = "No active programs yet. Add one in the Programs tab first."; return; }

            decimal fee = Db.ToDec(prog["Fee"]);
            decimal discount = BillingService.DiscountAmount(fee, numDiscount.Value);
            DateTime start = dtpStart.Value.Date;
            DateTime end = start.AddDays(Db.I(prog["DurationWeeks"]) * 7 - 1);

            string text = "Runs " + Ui.Date(start) + " to " + Ui.Date(end) + "   |   Fee " + Ui.Money(fee) +
                          "   |   Discount " + Ui.Money(discount) + "   |   Total " + Ui.Money(fee - discount);

            var member = memberPicker.SelectedRow;
            if (member != null && Db.S(member["MembershipStatus"]) != "Active")
                text += "\nNote: this member's membership is " + Db.S(member["MembershipStatus"]) + ". Only members with an active membership can join a program.";

            lblSummary.Text = text;
        }

        private void memberPicker_MemberChanged(object sender, EventArgs e) => UpdateSummary();

        private void cboProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedules();
            UpdateSummary();
        }

        private void cboSchedule_SelectedIndexChanged(object sender, EventArgs e) => UpdateSummary();

        private void dtpStart_ValueChanged(object sender, EventArgs e) => UpdateSummary();

        private void numDiscount_ValueChanged(object sender, EventArgs e) => UpdateSummary();

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            string memberId = memberPicker.SelectedMemberId;
            var sched = CurrentSchedule();
            int scheduleId = sched == null ? 0 : Db.I(sched["ScheduleID"]);

            EnrollmentResult result = null;
            if (!Ui.Run(() => result = EnrollmentService.Enroll(memberId, scheduleId, dtpStart.Value.Date, numDiscount.Value))) return;

            Ui.Info("Enrolled successfully.\n\nInvoice: " + result.InvoiceNo + "\nTotal due: " + Ui.Money(result.TotalDue) +
                    "\nProgram ends: " + Ui.Date(result.EndDate) + "\n\nThe invoice can be paid in the Payments page.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
