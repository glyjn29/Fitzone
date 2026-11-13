IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserID        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    FullName      NVARCHAR(100) NOT NULL,
    PasswordHash  NVARCHAR(200) NOT NULL,
    Salt          NVARCHAR(100) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL CHECK (Role IN ('Administrator','Staff','Cashier')),
    IsActive      INT NOT NULL DEFAULT 1
)
GO

IF OBJECT_ID(N'dbo.RolesPermissions', N'U') IS NULL
CREATE TABLE dbo.RolesPermissions (
    RoleName       NVARCHAR(20) NOT NULL,
    PermissionName NVARCHAR(50) NOT NULL,
    PRIMARY KEY (RoleName, PermissionName)
)
GO

IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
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
)
GO

IF OBJECT_ID(N'dbo.MembershipPlans', N'U') IS NULL
CREATE TABLE dbo.MembershipPlans (
    PlanID         INT IDENTITY(1,1) PRIMARY KEY,
    PlanName       NVARCHAR(100) NOT NULL UNIQUE,
    DurationMonths INT NOT NULL CHECK (DurationMonths > 0),
    Fee            DECIMAL(18,2) NOT NULL CHECK (Fee >= 0),
    Description    NVARCHAR(MAX) NULL,
    IsActive       INT NOT NULL DEFAULT 1
)
GO

IF OBJECT_ID(N'dbo.Memberships', N'U') IS NULL
CREATE TABLE dbo.Memberships (
    MembershipID   INT IDENTITY(1,1) PRIMARY KEY,
    MemberID       NVARCHAR(20) NOT NULL REFERENCES dbo.Members(MemberID),
    PlanID         INT NOT NULL REFERENCES dbo.MembershipPlans(PlanID),
    StartDate      NVARCHAR(10) NOT NULL,
    ExpirationDate NVARCHAR(10) NOT NULL,
    Status         NVARCHAR(10) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Frozen','Cancelled')),
    PausedOn       NVARCHAR(10) NULL,
    CHECK (ExpirationDate >= StartDate)
)
GO

IF COL_LENGTH(N'dbo.Memberships', N'PausedOn') IS NULL ALTER TABLE dbo.Memberships ADD PausedOn NVARCHAR(10) NULL
GO

IF OBJECT_ID(N'dbo.Renewals', N'U') IS NULL
CREATE TABLE dbo.Renewals (
    RenewalID          INT IDENTITY(1,1) PRIMARY KEY,
    MembershipID       INT NOT NULL REFERENCES dbo.Memberships(MembershipID),
    TransactionDate    NVARCHAR(10) NOT NULL,
    PlanID             INT NOT NULL REFERENCES dbo.MembershipPlans(PlanID),
    PreviousExpiration NVARCHAR(10) NOT NULL,
    NewExpiration      NVARCHAR(10) NOT NULL,
    InvoiceID          INT NULL,
    ProcessedBy        INT NULL REFERENCES dbo.Users(UserID)
)
GO

IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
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
)
GO

IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
CREATE TABLE dbo.Payments (
    PaymentID       INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceID       INT NOT NULL REFERENCES dbo.Invoices(InvoiceID),
    Amount          DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
    PaymentDate     NVARCHAR(10) NOT NULL,
    Method          NVARCHAR(30) NOT NULL,
    ReferenceNumber NVARCHAR(100) NULL,
    ReceivedBy      INT NULL REFERENCES dbo.Users(UserID)
)
GO

IF OBJECT_ID(N'dbo.SystemSettings', N'U') IS NULL
CREATE TABLE dbo.SystemSettings (
    SettingKey   NVARCHAR(100) PRIMARY KEY,
    SettingValue NVARCHAR(MAX) NOT NULL
)
GO

IF OBJECT_ID(N'dbo.WalkInVisits', N'U') IS NULL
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
)
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalkIn_Status' AND object_id = OBJECT_ID('dbo.WalkInVisits'))
CREATE INDEX IX_WalkIn_Status ON dbo.WalkInVisits(Status)
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Memberships_Member' AND object_id = OBJECT_ID('dbo.Memberships'))
CREATE INDEX IX_Memberships_Member ON dbo.Memberships(MemberID)
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Payments_Invoice' AND object_id = OBJECT_ID('dbo.Payments'))
CREATE INDEX IX_Payments_Invoice ON dbo.Payments(InvoiceID)
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Invoices_Member' AND object_id = OBJECT_ID('dbo.Invoices'))
CREATE INDEX IX_Invoices_Member ON dbo.Invoices(MemberID)
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'GymName') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'GymName', N'FITZONE GYM');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'GymAddress') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'GymAddress', N'123 Wellness St., Manila');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'GymContact') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'GymContact', N'09171234567');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'GymEmail') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'GymEmail', N'info@fitzonegym.com');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'RenewalNoticeDays') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'RenewalNoticeDays', N'7');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'GracePeriodDays') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'GracePeriodDays', N'3');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'RequireReferenceForNonCash') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'RequireReferenceForNonCash', N'true');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'WalkInRatePerHour') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'WalkInRatePerHour', N'50');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'WalkInGraceMinutes') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'WalkInGraceMinutes', N'0');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'WalkInPermSeeded') INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'WalkInPermSeeded', N'true');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Staff' AND PermissionName = N'ViewMembers') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Staff', N'ViewMembers');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Staff' AND PermissionName = N'RegisterMembers') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Staff', N'RegisterMembers');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Staff' AND PermissionName = N'ViewInvoices') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Staff', N'ViewInvoices');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Staff' AND PermissionName = N'ManageWalkIns') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Staff', N'ManageWalkIns');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Cashier' AND PermissionName = N'ViewMembers') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Cashier', N'ViewMembers');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Cashier' AND PermissionName = N'RecordPayments') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Cashier', N'RecordPayments');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Cashier' AND PermissionName = N'ViewInvoices') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Cashier', N'ViewInvoices');
IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Cashier' AND PermissionName = N'ManageWalkIns') INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Cashier', N'ManageWalkIns');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.MembershipPlans WHERE PlanName = N'Monthly') INSERT INTO dbo.MembershipPlans(PlanName, DurationMonths, Fee, Description, IsActive) VALUES (N'Monthly', 1, 1500, N'1 month access', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.MembershipPlans WHERE PlanName = N'Quarterly') INSERT INTO dbo.MembershipPlans(PlanName, DurationMonths, Fee, Description, IsActive) VALUES (N'Quarterly', 3, 4000, N'3 months access', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.MembershipPlans WHERE PlanName = N'Annual') INSERT INTO dbo.MembershipPlans(PlanName, DurationMonths, Fee, Description, IsActive) VALUES (N'Annual', 12, 12000, N'12 months access', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.MembershipPlans WHERE PlanName = N'Student') INSERT INTO dbo.MembershipPlans(PlanName, DurationMonths, Fee, Description, IsActive) VALUES (N'Student', 6, 7500, N'6 months access for students', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin') INSERT INTO dbo.Users(Username, FullName, PasswordHash, Salt, Role, IsActive) VALUES (N'admin', N'System Administrator', N'6+fXmg18+A6eE8rcspRiiVgrl9ye9tgsa1tD9BOrTFQ=', N'Tv2eL4Ouy8z2ySWOgs0ndA==', N'Administrator', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'staff1') INSERT INTO dbo.Users(Username, FullName, PasswordHash, Salt, Role, IsActive) VALUES (N'staff1', N'Juan Santos', N'oOZnbAWc6jxYvWQPBu2WJEopEQPnsUkixbx+9S4Frpc=', N'dVYXSj2ebKFLe5ORogieBg==', N'Staff', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'cashier1') INSERT INTO dbo.Users(Username, FullName, PasswordHash, Salt, Role, IsActive) VALUES (N'cashier1', N'Maria Lopez', N'DhjQHOoX2UsuSkLjNSXN5Axabw5c/MHHh1IrP9r5bLs=', N'T0PwgZ5PndT01T345rFonQ==', N'Cashier', 1);
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Invoices_Kind_v2' AND parent_object_id = OBJECT_ID('dbo.Invoices'))
BEGIN
    DECLARE @ck NVARCHAR(200);
    SELECT @ck = cc.name FROM sys.check_constraints cc
    WHERE cc.parent_object_id = OBJECT_ID('dbo.Invoices')
      AND cc.parent_column_id = (SELECT column_id FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Invoices') AND name = 'Kind');
    IF @ck IS NOT NULL EXEC('ALTER TABLE dbo.Invoices DROP CONSTRAINT [' + @ck + ']');
    ALTER TABLE dbo.Invoices ADD CONSTRAINT CK_Invoices_Kind_v2 CHECK (Kind IN ('Registration','Renewal','Prorated','Reactivation','Program'));
END
GO

IF OBJECT_ID(N'dbo.Coaches', N'U') IS NULL
CREATE TABLE dbo.Coaches (
    CoachID       INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    ContactNumber NVARCHAR(50)  NULL,
    Email         NVARCHAR(150) NULL,
    Specialty     NVARCHAR(100) NULL,
    IsActive      INT NOT NULL DEFAULT 1
);
GO

IF OBJECT_ID(N'dbo.Programs', N'U') IS NULL
CREATE TABLE dbo.Programs (
    ProgramID     INT IDENTITY(1,1) PRIMARY KEY,
    ProgramName   NVARCHAR(100) NOT NULL UNIQUE,
    Description   NVARCHAR(MAX) NULL,
    DurationWeeks INT NOT NULL CHECK (DurationWeeks > 0),
    Fee           DECIMAL(18,2) NOT NULL CHECK (Fee >= 0),
    MaxSlots      INT NOT NULL CHECK (MaxSlots > 0),
    IsActive      INT NOT NULL DEFAULT 1
);
GO

IF OBJECT_ID(N'dbo.ProgramPlans', N'U') IS NULL
CREATE TABLE dbo.ProgramPlans (
    ProgramPlanID INT IDENTITY(1,1) PRIMARY KEY,
    ProgramID     INT NOT NULL REFERENCES dbo.Programs(ProgramID),
    WeekNo        INT NOT NULL CHECK (WeekNo > 0),
    Title         NVARCHAR(100) NOT NULL,
    Details       NVARCHAR(MAX) NULL,
    UNIQUE (ProgramID, WeekNo)
);
GO

IF OBJECT_ID(N'dbo.ProgramSchedules', N'U') IS NULL
CREATE TABLE dbo.ProgramSchedules (
    ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
    ProgramID  INT NOT NULL REFERENCES dbo.Programs(ProgramID),
    CoachID    INT NOT NULL REFERENCES dbo.Coaches(CoachID),
    [DayOfWeek] NVARCHAR(10) NOT NULL CHECK ([DayOfWeek] IN ('Monday','Tuesday','Wednesday','Thursday','Friday','Saturday','Sunday')),
    StartTime  NVARCHAR(5) NOT NULL,
    EndTime    NVARCHAR(5) NOT NULL,
    MaxSlots   INT NOT NULL CHECK (MaxSlots > 0),
    CHECK (EndTime > StartTime)
);
GO

IF OBJECT_ID(N'dbo.ProgramEnrollments', N'U') IS NULL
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
);
GO

IF OBJECT_ID(N'dbo.ProgramAttendance', N'U') IS NULL
CREATE TABLE dbo.ProgramAttendance (
    AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
    EnrollmentID INT NOT NULL REFERENCES dbo.ProgramEnrollments(EnrollmentID),
    SessionDate  NVARCHAR(10) NOT NULL,
    Status       NVARCHAR(10) NOT NULL CHECK (Status IN ('Present','Absent')),
    Notes        NVARCHAR(MAX) NULL,
    UNIQUE (EnrollmentID, SessionDate)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProgramEnrollments_Member' AND object_id = OBJECT_ID('dbo.ProgramEnrollments'))
    CREATE INDEX IX_ProgramEnrollments_Member ON dbo.ProgramEnrollments(MemberID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProgramEnrollments_Schedule' AND object_id = OBJECT_ID('dbo.ProgramEnrollments'))
    CREATE INDEX IX_ProgramEnrollments_Schedule ON dbo.ProgramEnrollments(ScheduleID);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.RolesPermissions WHERE RoleName = N'Staff' AND PermissionName = N'EnrollPrograms')
    INSERT INTO dbo.RolesPermissions(RoleName, PermissionName) VALUES (N'Staff', N'EnrollPrograms');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'ProgramPermSeeded')
    INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'ProgramPermSeeded', N'true');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Coaches) AND NOT EXISTS (SELECT 1 FROM dbo.Programs)
BEGIN
    INSERT INTO dbo.Coaches(FullName, ContactNumber, Email, Specialty) VALUES
        (N'Rico Dela Cruz', N'09171112222', N'rico@fitzonegym.com', N'Strength and Conditioning'),
        (N'Ana Reyes', N'09173334444', N'ana@fitzonegym.com', N'Weight Loss and Cardio'),
        (N'Mark Villanueva', N'09175556666', N'mark@fitzonegym.com', N'Boxing');

    INSERT INTO dbo.Programs(ProgramName, Description, DurationWeeks, Fee, MaxSlots) VALUES
        (N'Weight Loss Program', N'8-week fat loss program with cardio, HIIT and meal guidance.', 8, 2500, 20),
        (N'Muscle Gain Program', N'12-week progressive strength program.', 12, 3500, 15),
        (N'Boxing Basics', N'6-week introduction to boxing technique and conditioning.', 6, 2000, 12);

    INSERT INTO dbo.ProgramPlans(ProgramID, WeekNo, Title, Details)
    SELECT p.ProgramID, v.WeekNo, v.Title, v.Details FROM (VALUES
        (N'Weight Loss Program', 1, N'Cardio foundation', N'30 minutes steady cardio, light full-body circuit, stretching.'),
        (N'Weight Loss Program', 2, N'HIIT introduction', N'20 minutes HIIT intervals, core work, meal planning basics.'),
        (N'Weight Loss Program', 3, N'Strength and burn', N'Compound lifts at moderate weight followed by 15 minutes cardio.'),
        (N'Muscle Gain Program', 1, N'Form and technique', N'Learn squat, bench press, deadlift and row with light weights.'),
        (N'Muscle Gain Program', 2, N'Hypertrophy block A', N'4 sets of 8-12 reps, upper/lower split.'),
        (N'Boxing Basics', 1, N'Stance and footwork', N'Guard, stance, basic footwork and jab drills.'),
        (N'Boxing Basics', 2, N'Punch combinations', N'Jab-cross, hooks and bag work.')
    ) AS v(ProgramName, WeekNo, Title, Details) JOIN dbo.Programs p ON p.ProgramName = v.ProgramName;

    INSERT INTO dbo.ProgramSchedules(ProgramID, CoachID, [DayOfWeek], StartTime, EndTime, MaxSlots)
    SELECT p.ProgramID, c.CoachID, v.Day, v.StartTime, v.EndTime, v.Slots FROM (VALUES
        (N'Weight Loss Program', N'Ana Reyes', N'Monday', N'17:00', N'18:00', 10),
        (N'Weight Loss Program', N'Ana Reyes', N'Wednesday', N'17:00', N'18:00', 10),
        (N'Muscle Gain Program', N'Rico Dela Cruz', N'Tuesday', N'18:00', N'19:30', 8),
        (N'Muscle Gain Program', N'Rico Dela Cruz', N'Thursday', N'18:00', N'19:30', 7),
        (N'Boxing Basics', N'Mark Villanueva', N'Saturday', N'09:00', N'10:30', 12)
    ) AS v(ProgramName, CoachName, Day, StartTime, EndTime, Slots)
    JOIN dbo.Programs p ON p.ProgramName = v.ProgramName JOIN dbo.Coaches c ON c.FullName = v.CoachName;
END
GO
