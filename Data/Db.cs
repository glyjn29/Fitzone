using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace FitZoneGym.Data
{
    public static class Db
    {
        public const string LocalDbServer = @"(LocalDB)\MSSQLLocalDB";
        public const string FileName = "Gymora.mdf";

        private static string _filePath;

        public static string AppDataDir
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FitZoneGym");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        public static string FilePath => _filePath ??= Locate();

        private static string Locate()
        {
            string projectDir = FindProjectDir();
            if (projectDir != null) return Path.Combine(projectDir, FileName);
            return Path.Combine(AppDataDir, FileName);
        }

        private static string FindProjectDir()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 8 && !string.IsNullOrEmpty(dir); i++)
            {
                if (File.Exists(Path.Combine(dir, "FitZoneGym.csproj"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            }
            return null;
        }

        public static string ConnectionString => new SqlConnectionStringBuilder
        {
            DataSource = LocalDbServer,
            AttachDBFilename = FilePath,
            IntegratedSecurity = true,
            Encrypt = false,
            ConnectTimeout = 30,
        }.ConnectionString;

        private static string MasterConnectionString => new SqlConnectionStringBuilder
        {
            DataSource = LocalDbServer,
            InitialCatalog = "master",
            IntegratedSecurity = true,
            Encrypt = false,
            ConnectTimeout = 30,
        }.ConnectionString;

        public static void EnsureDatabaseFile()
        {
            if (File.Exists(FilePath)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));

            string tempName = "Gymora_" + Guid.NewGuid().ToString("N");
            string log = Path.Combine(Path.GetDirectoryName(FilePath), Path.GetFileNameWithoutExtension(FilePath) + "_log.ldf");

            using var c = new SqlConnection(MasterConnectionString);
            c.Open();
            RunMaster(c, "CREATE DATABASE [" + tempName + "] ON PRIMARY (NAME = N'Gymora', FILENAME = N'" + FilePath.Replace("'", "''") +
                         "') LOG ON (NAME = N'Gymora_log', FILENAME = N'" + log.Replace("'", "''") + "')");
            RunMaster(c, "EXEC master.dbo.sp_detach_db @dbname = N'" + tempName + "', @skipchecks = 'true'");
        }

        private static void RunMaster(SqlConnection c, string sql)
        {
            using var cmd = c.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        public const string DateFormat = "yyyy-MM-dd";

        public static string D(DateTime d) => d.ToString(DateFormat, CultureInfo.InvariantCulture);

        public static DateTime ToDate(object v) =>
            DateTime.ParseExact(Convert.ToString(v, CultureInfo.InvariantCulture).Substring(0, 10), DateFormat, CultureInfo.InvariantCulture);

        public static decimal ToDec(object v) =>
            v == null || v == DBNull.Value ? 0m : Math.Round(Convert.ToDecimal(v, CultureInfo.InvariantCulture), 2);

        public static string S(object v) => v == null || v == DBNull.Value ? "" : Convert.ToString(v, CultureInfo.InvariantCulture);

        public static int I(object v) => v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v, CultureInfo.InvariantCulture);
    }

    public sealed class DbSession : IDisposable
    {
        private readonly SqlConnection _conn;
        private SqlTransaction _tx;

        public DbSession(bool transaction = false)
        {
            _conn = new SqlConnection(Db.ConnectionString);
            _conn.Open();
            if (transaction) _tx = _conn.BeginTransaction();
        }

        private SqlCommand Cmd(string sql, object[] args)
        {
            var cmd = _conn.CreateCommand();
            cmd.Transaction = _tx;
            cmd.CommandText = sql;
            for (int i = 0; i < args.Length; i++)
            {
                object v = args[i];
                if (v == null) v = DBNull.Value;
                else if (v is DateTime dt) v = Db.D(dt);
                else if (v is decimal m) v = Math.Round(m, 2);
                else if (v is bool b) v = b ? 1 : 0;
                cmd.Parameters.AddWithValue("@p" + i, v);
            }
            return cmd;
        }

        public int Exec(string sql, params object[] args)
        {
            using var cmd = Cmd(sql, args);
            return cmd.ExecuteNonQuery();
        }

        public long Insert(string sql, params object[] args)
        {
            using var cmd = Cmd(sql + "; SELECT CAST(SCOPE_IDENTITY() AS bigint);", args);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public object Scalar(string sql, params object[] args)
        {
            using var cmd = Cmd(sql, args);
            object v = cmd.ExecuteScalar();
            return v == DBNull.Value ? null : v;
        }

        public DataTable Query(string sql, params object[] args)
        {
            using var cmd = Cmd(sql, args);
            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            foreach (DataColumn c in table.Columns)
            {
                c.ReadOnly = false;
                if (c.DataType == typeof(string)) c.MaxLength = -1;
            }
            return table;
        }

        public DataRow Row(string sql, params object[] args)
        {
            var t = Query(sql, args);
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        public void Commit() { _tx?.Commit(); _tx = null; }

        public void Dispose()
        {
            try { _tx?.Rollback(); } catch { }
            _tx?.Dispose();
            _conn.Dispose();
        }

        public static DataTable Q(string sql, params object[] args) { using var s = new DbSession(); return s.Query(sql, args); }
        public static DataRow R(string sql, params object[] args) { using var s = new DbSession(); return s.Row(sql, args); }
        public static object V(string sql, params object[] args) { using var s = new DbSession(); return s.Scalar(sql, args); }
        public static int X(string sql, params object[] args) { using var s = new DbSession(); return s.Exec(sql, args); }
    }
}
