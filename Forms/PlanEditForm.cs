using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class PlanEditForm : Form
    {
        private readonly MembershipPlan _plan;
        private readonly InputGuard _guard;

        public PlanEditForm() : this(null) { }

        public PlanEditForm(MembershipPlan plan)
        {
            InitializeComponent();
            _plan = plan ?? new MembershipPlan();
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .Text(txtName, "Plan name", true, 100)
                .Number(numMonths, "Duration (months)")
                .Number(numFee, "Fee")
                .Text(txtDesc, "Description", false, 500);

            Text = plan == null ? "Add Plan" : "Edit Plan";
            if (plan != null)
            {
                txtName.Text = plan.PlanName;
                numMonths.Value = plan.DurationMonths;
                numFee.Value = plan.Fee;
                txtDesc.Text = plan.Description;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            _plan.PlanName = txtName.Text;
            _plan.DurationMonths = (int)numMonths.Value;
            _plan.Fee = numFee.Value;
            _plan.Description = txtDesc.Text;
            if (Ui.Run(() => PlanService.Save(_plan))) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
