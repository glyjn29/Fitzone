using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class ProgramWeekEditForm : Form
    {
        private readonly ProgramWeek _week;
        private readonly InputGuard _guard;

        public ProgramWeekEditForm() : this(0, null) { }

        public ProgramWeekEditForm(int programId, ProgramWeek week)
        {
            InitializeComponent();
            _week = week ?? new ProgramWeek { ProgramId = programId };
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .Number(numWeek, "Week number")
                .Text(txtTitle, "Plan title", true, 100)
                .Text(txtDetails, "Details", false, 1000);

            Text = week == null ? "Add Week" : "Edit Week";
            if (week != null)
            {
                numWeek.Value = Math.Min(52, Math.Max(1, week.WeekNo));
                txtTitle.Text = week.Title;
                txtDetails.Text = week.Details;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            _week.WeekNo = (int)numWeek.Value;
            _week.Title = txtTitle.Text;
            _week.Details = txtDetails.Text;
            if (Ui.Run(() => ProgramService.SaveWeek(_week))) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
