using FitZoneGym.Data;
using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class ProgramWeeksForm : Form
    {
        private readonly int _programId;

        public ProgramWeeksForm() : this(0, "", false) { }

        public ProgramWeeksForm(int programId, string programName, bool canManage)
        {
            InitializeComponent();
            _programId = programId;
            if (Ui.IsDesignTime) return;

            Text = "Weekly Plan - " + programName;
            btnAdd.Enabled = canManage;
            btnEdit.Enabled = canManage;
            btnDelete.Enabled = canManage;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Ui.IsDesignTime) return;
            LoadWeeks();
        }

        private void LoadWeeks()
        {
            Ui.Run(() =>
            {
                Ui.Bind(dgvWeeks, ProgramService.Weeks(_programId), new[] { "ProgramPlanID", "ProgramID" });
                dgvWeeks.Columns["WeekNo"].HeaderText = "Week";
                dgvWeeks.Columns["WeekNo"].FillWeight = 15;
                dgvWeeks.Columns["Title"].FillWeight = 40;
                dgvWeeks.Columns["Details"].FillWeight = 100;
            });
        }

        private ProgramWeek Selected() =>
            dgvWeeks.CurrentRow == null ? null : ProgramService.GetWeek(Db.I(dgvWeeks.CurrentRow.Cells["ProgramPlanID"].Value));

        private void OpenEditor(ProgramWeek week)
        {
            using (var f = new ProgramWeekEditForm(_programId, week))
                if (f.ShowDialog(this) == DialogResult.OK) LoadWeeks();
        }

        private void btnAdd_Click(object sender, EventArgs e) => OpenEditor(null);

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var w = Selected();
            if (w == null) { Ui.Info("Select a week first."); return; }
            OpenEditor(w);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var w = Selected();
            if (w == null) { Ui.Info("Select a week first."); return; }
            if (!Ui.Confirm("Delete the plan for week " + w.WeekNo + "?")) return;
            if (Ui.Run(() => ProgramService.DeleteWeek(w.ProgramPlanId))) LoadWeeks();
        }
    }
}