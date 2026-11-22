using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class CoachEditForm : Form
    {
        private readonly Coach _coach;
        private readonly InputGuard _guard;

        public CoachEditForm() : this(null) { }

        public CoachEditForm(Coach coach)
        {
            InitializeComponent();
            _coach = coach ?? new Coach();
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .PersonName(txtName, "Coach name", true)
                .Phone(txtContact, "Contact number", false)
                .Email(txtEmail, "Email address", false)
                .Text(txtSpecialty, "Specialty", false, 100);

            Text = coach == null ? "Add Coach" : "Edit Coach";
            if (coach != null)
            {
                txtName.Text = coach.FullName;
                txtContact.Text = coach.ContactNumber;
                txtEmail.Text = coach.Email;
                txtSpecialty.Text = coach.Specialty;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            _coach.FullName = txtName.Text;
            _coach.ContactNumber = txtContact.Text;
            _coach.Email = txtEmail.Text;
            _coach.Specialty = txtSpecialty.Text;
            if (Ui.Run(() => CoachService.Save(_coach))) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
