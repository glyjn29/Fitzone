using FitZoneGym.Data;
using FitZoneGym.Forms;

namespace FitZoneGym
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try
            {
                Schema.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The database (Gymora.mdf) could not be opened or created.\n\n" + ex.Message +
                    "\n\nTiyaking naka-install ang SQL Server LocalDB (kasama sa Visual Studio).",
                    "FITZONE GYM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }
                Nav.Run(new DashboardForm());
                if (!Nav.LoggedOut) break;
            }
        }
    }
}
