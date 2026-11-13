using System.Globalization;
using FitZoneGym.Data;

namespace FitZoneGym.Services
{
    public static class Settings
    {
        public static string Get(string key, string fallback = "")
        {
            object v = DbSession.V("SELECT SettingValue FROM SystemSettings WHERE SettingKey = @p0", key);
            return v == null ? fallback : Convert.ToString(v);
        }

        public static int GetInt(string key, int fallback) =>
            int.TryParse(Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : fallback;

        public static decimal GetDecimal(string key, decimal fallback) =>
            decimal.TryParse(Get(key), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal n) ? n : fallback;

        public static bool GetBool(string key, bool fallback) =>
            bool.TryParse(Get(key), out bool b) ? b : fallback;
    }

    public static class AuthService
    {
        public static AppUser Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ValidationException("Username is required.");
            if (string.IsNullOrEmpty(password)) throw new ValidationException("Password is required.");

            var row = DbSession.R("SELECT * FROM Users WHERE Username = @p0", username.Trim());
            if (row == null || !Security.Verify(password, Db.S(row["Salt"]), Db.S(row["PasswordHash"])))
            {
                throw new ValidationException("Invalid username or password.");
            }
            if (Db.I(row["IsActive"]) == 0)
                throw new ValidationException("This account is inactive. Contact an administrator.");

            var user = AppUser.FromRow(row);
            Session.Current = user;
            return user;
        }

        public static void Logout()
        {
            Session.Current = null;
        }
    }
}
