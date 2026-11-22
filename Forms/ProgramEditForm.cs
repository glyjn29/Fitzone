using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class ProgramEditForm : Form
    {
        private readonly GymProgram _program;
        private readonly InputGuard _guard;

        public ProgramEditForm() : this(null) { }

        public ProgramEditForm(GymProgram program)
        {
            InitializeComponent();
            _program = program ?? new GymProgram();
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .Text(txtName, "Program name", true, 100)
                .Text(txtDesc, "Description", false, 500)
                .Number(numWeeks, "Duration (weeks)")
                .Number(numFee, "Fee")
                .Number(numSlots, "Maximum slots");

            Text = program == null ? "Add Program" : "Edit Program";
            if (program != null)
            {
                txtName.Text = program.ProgramName;
                txtDesc.Text = program.Description;
                numWeeks.Value = Math.Min(52, Math.Max(1, program.DurationWeeks));
                numFee.Value = Math.Min(1000000m, Math.Max(0m, program.Fee));
                numSlots.Value = Math.Min(200, Math.Max(1, program.MaxSlots));
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            _program.ProgramName = txtName.Text;
            _program.Description = txtDesc.Text;
            _program.DurationWeeks = (int)numWeeks.Value;
            _program.Fee = numFee.Value;
            _program.MaxSlots = (int)numSlots.Value;
            if (Ui.Run(() => ProgramService.Save(_program))) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
