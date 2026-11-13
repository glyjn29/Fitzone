using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public sealed class NavItem
    {
        public string Key { get; set; }
        public string Text { get; set; }
        public string Glyph { get; set; } = "";
        public Func<bool> Visible { get; set; }
        public Func<Form> Create { get; set; }
    }

    public static class Nav
    {
        public static ApplicationContext Context { get; private set; }
        public static bool LoggedOut { get; private set; }

        public static readonly List<NavItem> Items = new List<NavItem>
        {
            new NavItem { Key = "dash", Glyph = "\uE80F", Text = "Dashboard", Visible = () => true, Create = () => new DashboardForm() },
            new NavItem { Key = "members", Glyph = "\uE716", Text = "Members", Visible = () => Session.Current.Can(Perm.ViewMembers), Create = () => new MembersForm() },
            new NavItem { Key = "plans", Glyph = "\uE8EC", Text = "Membership Plans", Visible = () => Session.Current.Can(Perm.ManagePlans) || Session.Current.Can(Perm.ViewMembers), Create = () => new PlansForm() },
            new NavItem { Key = "reg", Glyph = "\uE8FA", Text = "Registration & Renewal", Visible = () => Session.Current.Can(Perm.RegisterMembers), Create = () => new RegistrationForm() },
            new NavItem { Key = "programs", Glyph = "\uE7C1", Text = "Programs", Visible = () => Session.Current.Can(Perm.ManagePrograms) || Session.Current.Can(Perm.EnrollPrograms), Create = () => new ProgramsForm() },
            new NavItem { Key = "pay", Glyph = "\uE7BF", Text = "Payments", Visible = () => Session.Current.Can(Perm.RecordPayments), Create = () => new PaymentsForm() },
            new NavItem { Key = "walkin", Glyph = "\uE77B", Text = "Walk-In Clients", Visible = () => Session.Current.Can(Perm.ManageWalkIns), Create = () => new WalkInForm() },
            new NavItem { Key = "reports", Glyph = "\uE9D9", Text = "Reports Generation", Visible = () => Session.Current.Can(Perm.ViewReports), Create = () => new ReportsForm() },
            new NavItem { Key = "staff", Glyph = "\uE77B", Text = "User Management", Visible = () => Session.Current.Can(Perm.ManageStaff), Create = () => new StaffForm() },
        };

        public static void Run(Form first)
        {
            LoggedOut = false;
            first.WindowState = FormWindowState.Normal;
            first.StartPosition = FormStartPosition.CenterScreen;
            first.FormBorderStyle = FormBorderStyle.Sizable;
            first.Size = new Size(1340, 850);

            Context = new ApplicationContext(first);
            Application.Run(Context);
        }

        public static void Go(Form current, string key)
        {
            var item = Items.FirstOrDefault(i => i.Key == key && i.Visible());
            if (item == null) return;
            Form next = null;
            if (!Ui.Run(() => next = item.Create())) return;

            next.StartPosition = FormStartPosition.Manual;
            next.Bounds = current.Bounds;
            next.WindowState = current.WindowState;
            next.Show();
            Context.MainForm = next;
            current.Close();
        }

        public static void Logout(Form current)
        {
            using (var dlg = new LogoutDialog())
                if (dlg.ShowDialog(current) != DialogResult.Yes) return;
            ForceLogout(current);
        }

        public static void ForceLogout(Form current)
        {
            AuthService.Logout();
            LoggedOut = true;
            Context.MainForm = current;
            current.Close();
        }
    }
}
