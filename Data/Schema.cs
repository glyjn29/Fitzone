namespace FitZoneGym.Data
{
    public static class Schema
    {
        private static readonly string[] Statements =
        {
@"IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserID        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    FullName      NVARCHAR(100) NOT NULL,
    PasswordHash  NVARCHAR(200) NOT NULL,
    Salt          NVARCHAR(100) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL CHECK (Role IN ('Administrator','Staff','Cashier')),
    IsActive      INT NOT NULL DEFAULT 1
)",
@"IF OBJECT_ID(N'dbo.RolesPermissions', N'U') IS NULL
CREATE TABLE dbo.RolesPermissions (
    RoleName       NVARCHAR(20) NOT NULL,
    PermissionName NVARCHAR(50) NOT NULL,
    PRIMARY KEY (RoleName, PermissionName)
)",
@"IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
CREATE TABLE dbo.Members (
    MemberID         NVARCHAR(20)  PRIMARY KEY,
    FullName         NVARCHAR(100) NOT NULL,
    ContactNumber    NVARCHAR(50)  NOT NULL,
    Email            NVARCHAR(150) NULL,
    Gender           NVARCHAR(20)  NULL,
    BirthDate        NVARCHAR(10)  NULL,
    Address          NVARCHAR(MAX) NULL,
    PhotoPath        NVARCHAR(260) NULL,
    RegistrationDate NVARCHAR(10)  NOT NULL,
    AccountStatus    NVARCHAR(10)  NOT NULL DEFAULT 'Active' CHECK (AccountStatus IN ('Active','Inactive')),
    Notes            NVARCHAR(MAX) NULL
)",
@"IF OBJECT_ID(N'dbo.MembershipPlans', N'U') IS NULL
CREATE TABLE dbo.MembershipPlans (
    PlanID         INT IDENTITY(1,1) PRIMARY KEY,
    PlanName       NVARCHAR(100) NOT NULL UNIQUE,
    DurationMonths INT NOT NULL CHECK (DurationMonths > 0),
    Fee            DECIMAL(18,2) NOT NULL CHECK (Fee >= 0),
    Description    NVARCHAR(MAX) NULL,
    IsActive       INT NOT NULL DEFAULT 1
)",
@"IF OBJECT_ID(N'dbo.Memberships', N'U') IS NULL
CREATE TABLE dbo.Memberships (
    MembershipID   INT IDENTITY(1,1) PRIMARY KEY,
    MemberID       NVARCHAR(20) NOT NULL REFERENCES dbo.Members(MemberID),
    PlanID         INT NOT NULL REFERENCES dbo.MembershipPlans(PlanID),
    StartDate      NVARCHAR(10) NOT NULL,
    ExpirationDate NVARCHAR(10) NOT NULL,
    Status         NVARCHAR(10) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Frozen','Cancelled')),
    PausedOn       NVARCHAR(10) NULL,
    CHECK (ExpirationDate >= StartDate)
)",
@"IF COL_LENGTH(N'dbo.Memberships', N'PausedOn') IS NULL ALTER TABLE dbo.Memberships ADD PausedOn NVARCHAR(10) NULL",
@"IF OBJECT_ID(N'dbo.Renewals', N'U') IS NULL
CREATE TABLE dbo.Renewals (
    RenewalID          INT IDENTITY(1,1) PRIMARY KEY,
    MembershipID       INT NOT NULL REFERENCES dbo.Memberships(MembershipID),
    TransactionDate    NVARCHAR(10) NOT NULL,
    PlanID             INT NOT NULL REFERENCES dbo.MembershipPlans(PlanID),
    PreviousExpiration NVARCHAR(10) NOT NULL,
    NewExpiration      NVARCHAR(10) NOT NULL,
    InvoiceID          INT NULL,
    ProcessedBy        INT NULL REFERENCES dbo.Users(UserID)
)",
@"IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
CREATE TABLE dbo.Invoices (
    InvoiceID      INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNo      NVARCHAR(30) NOT NULL UNIQUE,
    MembershipID   INT NULL REFERENCES dbo.Memberships(MembershipID),
    MemberID       NVARCHAR(20) NOT NULL REFERENCES dbo.Members(MemberID),
    Kind           NVARCHAR(20) NOT NULL DEFAULT 'Registration' CHECK (Kind IN ('Registration','Renewal','Prorated','Reactivation')),
    InvoiceDate    NVARCHAR(10) NOT NULL,
    BillingStart   NVARCHAR(10) NULL,
    BillingEnd     NVARCHAR(10) NULL,
    BaseCharge     DECIMAL(18,2) NOT NULL CHECK (BaseCharge >= 0),
    Discount       DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (Discount >= 0),
    AdditionalFees DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (AdditionalFees >= 0),
    TotalDue       DECIMAL(18,2) NOT NULL CHECK (TotalDue >= 0),
    Status         NVARCHAR(20) NOT NULL DEFAULT 'Unpaid' CHECK (Status IN ('Unpaid','Partially Paid','Paid','Voided')),
    VoidReason     NVARCHAR(MAX) NULL,
    CreatedBy      INT NULL REFERENCES dbo.Users(UserID)
)",
@"IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
CREATE TABLE dbo.Payments (
    PaymentID       INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceID       INT NOT NULL REFERENCES dbo.Invoices(InvoiceID),
    Amount          DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
    PaymentDate     NVARCHAR(10) NOT NULL,
    Method          NVARCHAR(30) NOT NULL,
    ReferenceNumber NVARCHAR(100) NULL,
    ReceivedBy      INT NULL REFERENCES dbo.Users(UserID)
)",
@"IF OBJECT_ID(N'dbo.SystemSettings', N'U') IS NULL
CREATE TABLE dbo.SystemSettings (
    SettingKey   NVARCHAR(100) PRIMARY KEY,
    SettingValue NVARCHAR(MAX) NOT NULL
)",
@"IF OBJECT_ID(N'dbo.WalkInVisits', N'U') IS NULL
CREATE TABLE dbo.WalkInVisits (
    VisitID         INT IDENTITY(1,1) PRIMARY KEY,
    ClientName      NVARCHAR(100) NOT NULL,
    ContactNumber   NVARCHAR(50)  NULL,
    TimeIn          NVARCHAR(19)  NOT NULL,
    TimeOut         NVARCHAR(19)  NULL,
    HoursCharged    INT NULL,
    RatePerHour     DECIMAL(18,2) NOT NULL,
    Amount          DECIMAL(18,2) NULL,
    PaymentMethod   NVARCHAR(30)  NULL,
    ReferenceNumber NVARCHAR(100) NULL,
    Status          NVARCHAR(10)  NOT NULL DEFAULT 'Inside' CHECK (Status IN ('Inside','Completed','Voided')),
    VoidReason      NVARCHAR(MAX) NULL,
    CheckedInBy     INT NULL REFERENCES dbo.Users(UserID),
    CheckedOutBy    INT NULL REFERENCES dbo.Users(UserID)
)",
@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalkIn_Status' AND object_id = OBJECT_ID('dbo.WalkInVisits'))
CREATE INDEX IX_WalkIn_Status ON dbo.WalkInVisits(Status)",
@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Memberships_Member' AND object_id = OBJECT_ID('dbo.Memberships'))
CREATE INDEX IX_Memberships_Member ON dbo.Memberships(MemberID)",
@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Payments_Invoice' AND object_id = OBJECT_ID('dbo.Payments'))
CREATE INDEX IX_Payments_Invoice ON dbo.Payments(InvoiceID)",
@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Invoices_Member' AND object_id = OBJECT_ID('dbo.Invoices'))
CREATE INDEX IX_Invoices_Member ON dbo.Invoices(MemberID)",
@"IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Invoices_Kind_v2' AND parent_object_id = OBJECT_ID('dbo.Invoices'))
BEGIN
    DECLARE @ck NVARCHAR(200);
    SELECT @ck = cc.name FROM sys.check_constraints cc
    WHERE cc.parent_object_id = OBJECT_ID('dbo.Invoices')
      AND cc.parent_column_id = (SELECT column_id FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Invoices') AND name = 'Kind');
    IF @ck IS NOT NULL EXEC('ALTER TABLE dbo.Invoices DROP CONSTRAINT [' + @ck + ']');
    ALTER TABLE dbo.Invoices ADD CONSTRAINT CK_Invoices_Kind_v2 CHECK (Kind IN ('Registration','Renewal','Prorated','Reactivation','Program'));
END",
@"IF OBJECT_ID(N'dbo.Coaches', N'U') IS NULL
CREATE TABLE dbo.Coaches (
    CoachID       INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    ContactNumber NVARCHAR(50)  NULL,
    Email         NVARCHAR(150) NULL,
    Specialty     NVARCHAR(100) NULL,
    IsActive      INT NOT NULL DEFAULT 1
)",
@"IF OBJECT_ID(N'dbo.Programs', N'U') IS NULL
CREATE TABLE dbo.Programs (
    ProgramID     INT IDENTITY(1,1) PRIMARY KEY,
    ProgramName   NVARCHAR(100) NOT NULL UNIQUE,
    Description   NVARCHAR(MAX) NULL,
    DurationWeeks INT NOT NULL CHECK (DurationWeeks > 0),
    Fee           DECIMAL(18,2) NOT NULL CHECK (Fee >= 0),
    MaxSlots      INT NOT NULL CHECK (MaxSlots > 0),
    IsActive      INT NOT NULL DEFAULT 1
)",
@"IF OBJECT_ID(N'dbo.ProgramPlans', N'U') IS NULL
CREATE TABLE dbo.ProgramPlans (
    ProgramPlanID INT IDENTITY(1,1) PRIMARY KEY,
    ProgramID     INT NOT NULL REFERENCES dbo.Programs(ProgramID),
    WeekNo        INT NOT NULL CHECK (WeekNo > 0),
    Title         NVARCHAR(100) NOT NULL,
    Details       NVARCHAR(MAX) NULL,
    UNIQUE (ProgramID, WeekNo)
)",
@"IF OBJECT_ID(N'dbo.ProgramSchedules', N'U') IS NULL
CREATE TABLE dbo.ProgramSchedules (
    ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
    ProgramID  INT NOT NULL REFERENCES dbo.Programs(ProgramID),
    CoachID    INT NOT NULL REFERENCES dbo.Coaches(CoachID),
    [DayOfWeek] NVARCHAR(10) NOT NULL CHECK ([DayOfWeek] IN ('Monday','Tuesday','Wednesday','Thursday','Friday','Saturday','Sunday')),
    StartTime  NVARCHAR(5) NOT NULL,
    EndTime    NVARCHAR(5) NOT NULL,
    MaxSlots   INT NOT NULL CHECK (MaxSlots > 0),
    CHECK (EndTime > StartTime)
)",
@"IF OBJECT_ID(N'dbo.ProgramEnrollments', N'U') IS NULL
CREATE TABLE dbo.ProgramEnrollments (
    EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
    MemberID     NVARCHAR(20) NOT NULL REFERENCES dbo.Members(MemberID),
    ScheduleID   INT NOT NULL REFERENCES dbo.ProgramSchedules(ScheduleID),
    ProgramID    INT NOT NULL REFERENCES dbo.Programs(ProgramID),
    EnrolledBy   INT NULL REFERENCES dbo.Users(UserID),
    EnrollDate   NVARCHAR(10) NOT NULL,
    StartDate    NVARCHAR(10) NOT NULL,
    EndDate      NVARCHAR(10) NOT NULL,
    Status       NVARCHAR(10) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Completed','Cancelled')),
    InvoiceID    INT NULL REFERENCES dbo.Invoices(InvoiceID),
    Notes        NVARCHAR(MAX) NULL,
    CHECK (EndDate >= StartDate)
)",
@"IF OBJECT_ID(N'dbo.ProgramAttendance', N'U') IS NULL
CREATE TABLE dbo.ProgramAttendance (
    AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
    EnrollmentID INT NOT NULL REFERENCES dbo.ProgramEnrollments(EnrollmentID),
    SessionDate  NVARCHAR(10) NOT NULL,
    Status       NVARCHAR(10) NOT NULL CHECK (Status IN ('Present','Absent')),
    Notes        NVARCHAR(MAX) NULL,
    UNIQUE (EnrollmentID, SessionDate)
)",
@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProgramEnrollments_Member' AND object_id = OBJECT_ID('dbo.ProgramEnrollments'))
CREATE INDEX IX_ProgramEnrollments_Member ON dbo.ProgramEnrollments(MemberID)",
@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProgramEnrollments_Schedule' AND object_id = OBJECT_ID('dbo.ProgramEnrollments'))
CREATE INDEX IX_ProgramEnrollments_Schedule ON dbo.ProgramEnrollments(ScheduleID)",
        };

        public static void EnsureCreated()
        {
            Db.EnsureDatabaseFile();
            using var s = new DbSession(true);
            foreach (string stmt in Statements) s.Exec(stmt);
            Seed(s);
            s.Commit();
        }

        private static void Seed(DbSession s)
        {
            var defaults = new (string, string)[]
            {
                ("GymName", "FITZONE GYM"),
                ("GymAddress", "123 Wellness St., Manila"),
                ("GymContact", "09171234567"),
                ("GymEmail", "info@fitzonegym.com"),
                ("RenewalNoticeDays", "7"),
                ("GracePeriodDays", "3"),
                ("RequireReferenceForNonCash", "true"),
                ("WalkInRatePerHour", "50"),
                ("WalkInGraceMinutes", "0"),
            };
            foreach (var (k, v) in defaults)
                s.Exec("IF NOT EXISTS (SELECT 1 FROM SystemSettings WHERE SettingKey = @p0) INSERT INTO SystemSettings(SettingKey, SettingValue) VALUES (@p0, @p1)", k, v);

            var perms = new Dictionary<string, string[]>
            {
                ["Staff"] = new[] { Perm.ViewMembers, Perm.RegisterMembers, Perm.ViewInvoices },
                ["Cashier"] = new[] { Perm.ViewMembers, Perm.RecordPayments, Perm.ViewInvoices },
            };
            if (Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM RolesPermissions")) == 0)
                foreach (var kv in perms)
                    foreach (var p in kv.Value)
                        s.Exec("INSERT INTO RolesPermissions(RoleName, PermissionName) VALUES (@p0, @p1)", kv.Key, p);

            if (s.Scalar("SELECT SettingValue FROM SystemSettings WHERE SettingKey = 'WalkInPermSeeded'") == null)
            {
                foreach (var role in new[] { "Staff", "Cashier" })
                    s.Exec("IF NOT EXISTS (SELECT 1 FROM RolesPermissions WHERE RoleName = @p0 AND PermissionName = @p1) INSERT INTO RolesPermissions(RoleName, PermissionName) VALUES (@p0, @p1)",
                        role, Perm.ManageWalkIns);
                s.Exec("INSERT INTO SystemSettings(SettingKey, SettingValue) VALUES ('WalkInPermSeeded', 'true')");
            }

            if (Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM MembershipPlans")) == 0)
            {
                s.Exec("INSERT INTO MembershipPlans(PlanName, DurationMonths, Fee, Description) VALUES ('Monthly',1,1500,'1 month access')");
                s.Exec("INSERT INTO MembershipPlans(PlanName, DurationMonths, Fee, Description) VALUES ('Quarterly',3,4000,'3 months access')");
                s.Exec("INSERT INTO MembershipPlans(PlanName, DurationMonths, Fee, Description) VALUES ('Annual',12,12000,'12 months access')");
                s.Exec("INSERT INTO MembershipPlans(PlanName, DurationMonths, Fee, Description) VALUES ('Student',6,7500,'6 months access for students')");
            }

            if (s.Scalar("SELECT SettingValue FROM SystemSettings WHERE SettingKey = 'ProgramPermSeeded'") == null)
            {
                s.Exec("IF NOT EXISTS (SELECT 1 FROM RolesPermissions WHERE RoleName = @p0 AND PermissionName = @p1) INSERT INTO RolesPermissions(RoleName, PermissionName) VALUES (@p0, @p1)",
                    "Staff", Perm.EnrollPrograms);
                s.Exec("INSERT INTO SystemSettings(SettingKey, SettingValue) VALUES ('ProgramPermSeeded', 'true')");
            }

            if (Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM Coaches")) == 0 && Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM Programs")) == 0)
            {
                long rico = s.Insert("INSERT INTO Coaches(FullName, ContactNumber, Email, Specialty) VALUES (@p0,@p1,@p2,@p3)",
                    "Rico Dela Cruz", "09171112222", "rico@fitzonegym.com", "Strength and Conditioning");
                long ana = s.Insert("INSERT INTO Coaches(FullName, ContactNumber, Email, Specialty) VALUES (@p0,@p1,@p2,@p3)",
                    "Ana Reyes", "09173334444", "ana@fitzonegym.com", "Weight Loss and Cardio");
                long mark = s.Insert("INSERT INTO Coaches(FullName, ContactNumber, Email, Specialty) VALUES (@p0,@p1,@p2,@p3)",
                    "Mark Villanueva", "09175556666", "mark@fitzonegym.com", "Boxing");

                long loss = s.Insert("INSERT INTO Programs(ProgramName, Description, DurationWeeks, Fee, MaxSlots) VALUES (@p0,@p1,@p2,@p3,@p4)",
                    "Weight Loss Program", "8-week fat loss program with cardio, HIIT and meal guidance.", 8, 2500m, 20);
                long muscle = s.Insert("INSERT INTO Programs(ProgramName, Description, DurationWeeks, Fee, MaxSlots) VALUES (@p0,@p1,@p2,@p3,@p4)",
                    "Muscle Gain Program", "12-week progressive strength program.", 12, 3500m, 15);
                long boxing = s.Insert("INSERT INTO Programs(ProgramName, Description, DurationWeeks, Fee, MaxSlots) VALUES (@p0,@p1,@p2,@p3,@p4)",
                    "Boxing Basics", "6-week introduction to boxing technique and conditioning.", 6, 2000m, 12);

                var weeks = new (long program, int week, string title, string details)[]
                {
                    (loss, 1, "Cardio foundation", "30 minutes steady cardio, light full-body circuit, stretching."),
                    (loss, 2, "HIIT introduction", "20 minutes HIIT intervals, core work, meal planning basics."),
                    (loss, 3, "Strength and burn", "Compound lifts at moderate weight followed by 15 minutes cardio."),
                    (muscle, 1, "Form and technique", "Learn squat, bench press, deadlift and row with light weights."),
                    (muscle, 2, "Hypertrophy block A", "4 sets of 8-12 reps, upper/lower split."),
                    (boxing, 1, "Stance and footwork", "Guard, stance, basic footwork and jab drills."),
                    (boxing, 2, "Punch combinations", "Jab-cross, hooks and bag work."),
                };
                foreach (var w in weeks)
                    s.Exec("INSERT INTO ProgramPlans(ProgramID, WeekNo, Title, Details) VALUES (@p0,@p1,@p2,@p3)", w.program, w.week, w.title, w.details);

                var schedules = new (long program, long coach, string day, string start, string end, int slots)[]
                {
                    (loss, ana, "Monday", "17:00", "18:00", 10),
                    (loss, ana, "Wednesday", "17:00", "18:00", 10),
                    (muscle, rico, "Tuesday", "18:00", "19:30", 8),
                    (muscle, rico, "Thursday", "18:00", "19:30", 7),
                    (boxing, mark, "Saturday", "09:00", "10:30", 12),
                };
                foreach (var x in schedules)
                    s.Exec("INSERT INTO ProgramSchedules(ProgramID, CoachID, [DayOfWeek], StartTime, EndTime, MaxSlots) VALUES (@p0,@p1,@p2,@p3,@p4,@p5)",
                        x.program, x.coach, x.day, x.start, x.end, x.slots);
            }

            if (Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM Users")) == 0)
            {
                AddUser(s, "admin", "System Administrator", "Admin@123", "Administrator");
                AddUser(s, "staff1", "Juan Santos", "Staff@123", "Staff");
                AddUser(s, "cashier1", "Maria Lopez", "Cashier@123", "Cashier");
            }
        }

        private static void AddUser(DbSession s, string username, string fullName, string password, string role)
        {
            string salt = Security.NewSalt();
            s.Exec("INSERT INTO Users(Username, FullName, PasswordHash, Salt, Role, IsActive) VALUES (@p0,@p1,@p2,@p3,@p4,1)",
                username, fullName, Security.Hash(password, salt), salt, role);
        }
    }
}
