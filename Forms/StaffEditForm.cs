using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class StaffEditForm : Form
    {
        private readonly int _userId;

        private readonly InputGuard _guard;

        public StaffEditForm() : this(false) { }

        private StaffEditForm(bool isEdit)
        {
            InitializeComponent();
            Text = "Add Staff";
            cboRole.SelectedItem = "Staff";
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this);
            if (!isEdit) _guard.Username(txtUser, "Username", true);
            _guard.PersonName(txtName, "Full name", true)
                  .Required(cboRole, "Role")
                  .Password(txtPass, isEdit ? "New password" : "Password", !isEdit, true);
        }

        public StaffEditForm(int userId, string username, string fullName, string role, bool active) : this(true)
        {
            _userId = userId;
            Text = "Edit Staff";
            txtUser.Text = username;
            txtUser.ReadOnly = true;
            txtName.Text = fullName;
            chkActive.Checked = active;
            cboRole.SelectedItem = role;
            lblPass.Text = "New password";
            lblHint.Text = "Leave the password blank to keep the current one.";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;
            string role = cboRole.SelectedItem as string;
            if (string.IsNullOrEmpty(role)) { Ui.Info("Select a role."); return; }
            bool ok = Ui.Run(() =>
            {
                if (_userId == 0) StaffService.Add(txtUser.Text, txtName.Text, role, txtPass.Text, chkActive.Checked);
                else StaffService.Update(_userId, txtName.Text, role, chkActive.Checked, txtPass.Text);
            });
            if (ok) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
