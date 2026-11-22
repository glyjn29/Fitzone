using System.Data;
using FitZoneGym.Data;
using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class MemberEditForm : Form
    {
        private readonly string _memberId;
        private readonly InputGuard _guard;
        private DataTable _plans;
        private string _storedPhoto;
        private string _newPhoto;
        private bool _hasMembership;
        private bool _wasPaused;

        public MemberEditForm() : this(null) { }

        public MemberEditForm(string memberId)
        {
            InitializeComponent();
            _memberId = memberId;
            cboGender.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            dtpBirth.Value = DateTime.Today.AddYears(-25);
            dtpBirth.Checked = false;
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .PersonName(txtName, "Full name", true)
                .Phone(txtContact, "Contact number", true)
                .Email(txtEmail, "Email address", false)
                .Date(dtpBirth, "Birth date", () => dtpBirth.Checked ? DateTime.Today.AddYears(-110) : (DateTime?)null,
                      () => dtpBirth.Checked ? DateTime.Today : (DateTime?)null, "Birth date is not realistic (over 110 years ago).", "Birth date cannot be in the future.")
                .Text(txtAddress, "Address", false, 250)
                .Text(txtNotes, "Notes", false, 500);

            Text = memberId == null ? "Add Member" : "Edit Member - " + memberId;
            if (memberId == null)
            {
                lblStatus.Visible = false;
                cboStatus.Visible = false;
                _plans = PlanService.List(true);
                cboPlan.Items.Add("(none - register membership later)");
                foreach (DataRow r in _plans.Rows)
                    cboPlan.Items.Add(Db.S(r["PlanName"]) + "  -  " + Ui.Money(Db.ToDec(r["Fee"])) + " / " + Db.I(r["DurationMonths"]) + " mo");
                cboPlan.SelectedIndex = 0;
            }
            else
            {
                cboPlan.Items.Clear();
                cboPlan.Items.AddRange(new object[] { "Active", "Inactive" });
                lblStart.Visible = false;
                dtpStart.Visible = false;
                LoadMember();
            }
        }

        private void LoadMember()
        {
            var m = MemberService.Get(_memberId);
            if (m == null) { Ui.Warn("This member no longer exists."); DialogResult = DialogResult.Cancel; return; }
            txtName.Text = m.FullName;
            txtContact.Text = m.ContactNumber;
            txtEmail.Text = m.Email;
            cboGender.SelectedItem = string.IsNullOrEmpty(m.Gender) ? "" : m.Gender;
            if (m.BirthDate.HasValue) { dtpBirth.Value = m.BirthDate.Value; dtpBirth.Checked = true; }
            txtAddress.Text = m.Address;
            txtNotes.Text = m.Notes;
            cboStatus.SelectedItem = m.AccountStatus;
            var ms = MembershipService.Latest(_memberId);
            if (ms == null)
            {
                cboPlan.Items.Clear();
                cboPlan.Items.Add("(no membership)");
                cboPlan.SelectedIndex = 0;
                cboPlan.Enabled = false;
            }
            else
            {
                _hasMembership = true;
                _wasPaused = ms.StoredStatus == "Frozen";
                cboPlan.SelectedItem = _wasPaused ? "Inactive" : "Active";
            }
            _storedPhoto = string.IsNullOrEmpty(m.PhotoPath) ? null : m.PhotoPath;
            ShowPhoto(MemberService.PhotoFullPath(_storedPhoto));
        }

        private void ShowPhoto(string path)
        {
            var old = picPhoto.Image;
            picPhoto.Image = null;
            old?.Dispose();
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                using var stream = new MemoryStream(File.ReadAllBytes(path));
                using var img = Image.FromStream(stream);
                picPhoto.Image = new Bitmap(img);
            }
            catch
            {
                Ui.Warn("The picture could not be displayed.");
            }
        }

        private void btnPhoto_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Choose member photo",
                Filter = "Pictures|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (!Ui.Run(() => MemberService.ValidatePhoto(dlg.FileName))) return;
            _newPhoto = dlg.FileName;
            ShowPhoto(_newPhoto);
        }

        private void btnRemovePhoto_Click(object sender, EventArgs e)
        {
            _newPhoto = null;
            _storedPhoto = null;
            ShowPhoto(null);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_guard.Validate()) return;

            var m = new Member
            {
                MemberId = _memberId,
                FullName = txtName.Text,
                ContactNumber = txtContact.Text,
                Email = txtEmail.Text,
                Gender = Convert.ToString(cboGender.SelectedItem),
                Address = txtAddress.Text,
                Notes = txtNotes.Text,
                BirthDate = dtpBirth.Checked ? dtpBirth.Value.Date : (DateTime?)null,
                AccountStatus = _memberId == null ? "Active" : Convert.ToString(cboStatus.SelectedItem),
                PhotoPath = _storedPhoto,
            };

            bool saved = Ui.Run(() =>
            {
                if (_newPhoto != null) m.PhotoPath = MemberService.SavePhoto(_newPhoto);
                if (_memberId == null)
                {
                    string id = MemberService.Add(m);
                    string msg = "Member saved with ID " + id + ".";
                    if (cboPlan.SelectedIndex > 0)
                    {
                        int planId = Db.I(_plans.Rows[cboPlan.SelectedIndex - 1]["PlanID"]);
                        string inv = MembershipService.Register(id, planId, dtpStart.Value.Date, 0m, 0m, "Cash", null);
                        msg += "\nMembership registered and invoice " + inv + " created (unpaid).";
                    }
                    Ui.Info(msg);
                }
                else
                {
                    string note = "";
                    bool wantPaused = Convert.ToString(cboPlan.SelectedItem) == "Inactive";
                    if (_hasMembership && wantPaused != _wasPaused)
                        note = "\n" + MembershipPause.SetPaused(_memberId, wantPaused);
                    MemberService.Update(m);
                    Ui.Info("Member updated." + note);
                }
            });
            if (saved) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
