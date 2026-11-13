using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class CoachEditForm : Form
    {
        private readonly Coach _coach;

        public CoachEditForm() : this(null) { }

        public CoachEditForm(Coach coach)
        {
            InitializeComponent();
            _coach = coach ?? new Coach();
            if (Ui.IsDesignTime) return;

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
            _coach.FullName = txtName.Text;
            _coach.ContactNumber = txtContact.Text;
            _coach.Email = txtEmail.Text;
            _coach.Specialty = txtSpecialty.Text;
            if (Ui.Run(() => CoachService.Save(_coach))) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
