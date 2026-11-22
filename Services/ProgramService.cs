                                    using System.Data;
using System.Globalization;
using FitZoneGym.Data;

namespace FitZoneGym.Services
{
    public static class CoachService
    {
        public static DataTable List(bool activeOnly = false) =>
            DbSession.Q("SELECT CoachID, FullName, ContactNumber, Email, Specialty, IsActive FROM Coaches " +
                        (activeOnly ? "WHERE IsActive = 1 " : "") + "ORDER BY FullName");

        public static Coach Get(int coachId)
        {
            var r = DbSession.R("SELECT * FROM Coaches WHERE CoachID = @p0", coachId);
            if (r == null) return null;
            return new Coach
            {
                CoachId = Db.I(r["CoachID"]),
                FullName = Db.S(r["FullName"]),
                ContactNumber = Db.S(r["ContactNumber"]),
                Email = Db.S(r["Email"]),
                Specialty = Db.S(r["Specialty"]),
                IsActive = Db.I(r["IsActive"]) == 1,
            };
        }

        public static void Validate(Coach c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName)) throw new ValidationException("Coach name is required.");
            if (!string.IsNullOrWhiteSpace(c.ContactNumber) && c.ContactNumber.Trim().Length < 7)
                throw new ValidationException("Contact number looks too short.");
            if (!string.IsNullOrWhiteSpace(c.Email) && (!c.Email.Contains('@') || c.Email.Trim().Contains(' ')))
                throw new ValidationException("Enter a valid email address.");
        }

        public static void Save(Coach c)
        {
            Session.Require(Perm.ManagePrograms);
            Validate(c);
            using var s = new DbSession(true);
            if (s.Scalar("SELECT 1 FROM Coaches WHERE LOWER(FullName) = LOWER(@p0) AND CoachID <> @p1", c.FullName.Trim(), c.CoachId) != null)
                throw new ValidationException("A coach named '" + c.FullName.Trim() + "' already exists.");

            if (c.CoachId == 0)
                s.Exec("INSERT INTO Coaches(FullName, ContactNumber, Email, Specialty, IsActive) VALUES (@p0,@p1,@p2,@p3,1)",
                    c.FullName.Trim(), Nz(c.ContactNumber), Nz(c.Email), Nz(c.Specialty));
            else
                s.Exec("UPDATE Coaches SET FullName=@p1, ContactNumber=@p2, Email=@p3, Specialty=@p4 WHERE CoachID=@p0",
                    c.CoachId, c.FullName.Trim(), Nz(c.ContactNumber), Nz(c.Email), Nz(c.Specialty));
            s.Commit();
        }

        public static void SetActive(int coachId, bool active)
        {
            Session.Require(Perm.ManagePrograms);
            if (!active && DbSession.V(@"SELECT 1 FROM ProgramEnrollments e JOIN ProgramSchedules sc ON sc.ScheduleID = e.ScheduleID
                                          WHERE sc.CoachID = @p0 AND e.Status = 'Active'", coachId) != null)
                throw new ValidationException("This coach still has active program enrollments.");
            DbSession.X("UPDATE Coaches SET IsActive = @p1 WHERE CoachID = @p0", coachId, active);
        }

        internal static object Nz(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
    }

    public static class ProgramService
    {
        public static readonly string[] Days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        public static DataTable List(bool activeOnly = false) =>
            DbSession.Q(@"SELECT p.ProgramID, p.ProgramName, p.DurationWeeks, p.Fee, p.MaxSlots, p.IsActive, p.Description,
                                 (SELECT COUNT(*) FROM ProgramEnrollments e WHERE e.ProgramID = p.ProgramID AND e.Status = 'Active') AS Enrolled
                          FROM Programs p " + (activeOnly ? "WHERE p.IsActive = 1 " : "") + "ORDER BY p.ProgramName");

        public static GymProgram Get(int programId)
        {
            var r = DbSession.R("SELECT * FROM Programs WHERE ProgramID = @p0", programId);
            if (r == null) return null;
            return new GymProgram
            {
                ProgramId = Db.I(r["ProgramID"]),
                ProgramName = Db.S(r["ProgramName"]),
                Description = Db.S(r["Description"]),
                DurationWeeks = Db.I(r["DurationWeeks"]),
                Fee = Db.ToDec(r["Fee"]),
                MaxSlots = Db.I(r["MaxSlots"]),
                IsActive = Db.I(r["IsActive"]) == 1,
            };
        }

        public static void Validate(GymProgram p)
        {
            if (string.IsNullOrWhiteSpace(p.ProgramName)) throw new ValidationException("Program name is required.");
            if (p.DurationWeeks < 1 || p.DurationWeeks > 52) throw new ValidationException("Duration must be between 1 and 52 weeks.");
            if (p.Fee <= 0m) throw new ValidationException("Fee must be greater than zero.");
            if (p.MaxSlots < 1 || p.MaxSlots > 200) throw new ValidationException("Maximum slots must be between 1 and 200.");
        }

        public static void Save(GymProgram p)
        {
            Session.Require(Perm.ManagePrograms);
            Validate(p);
            using var s = new DbSession(true);
            if (s.Scalar("SELECT 1 FROM Programs WHERE ProgramName = @p0 AND ProgramID <> @p1", p.ProgramName.Trim(), p.ProgramId) != null)
                throw new ValidationException("A program named '" + p.ProgramName.Trim() + "' already exists.");

            if (p.ProgramId == 0)
            {
                s.Exec("INSERT INTO Programs(ProgramName, Description, DurationWeeks, Fee, MaxSlots, IsActive) VALUES (@p0,@p1,@p2,@p3,@p4,1)",
                    p.ProgramName.Trim(), CoachService.Nz(p.Description), p.DurationWeeks, p.Fee, p.MaxSlots);
            }
            else
            {
                int active = Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM ProgramEnrollments WHERE ProgramID = @p0 AND Status = 'Active'", p.ProgramId));
                if (p.MaxSlots < active)
                    throw new ValidationException("Maximum slots cannot be lower than the " + active + " member(s) currently enrolled.");
                s.Exec("UPDATE Programs SET ProgramName=@p1, Description=@p2, DurationWeeks=@p3, Fee=@p4, MaxSlots=@p5 WHERE ProgramID=@p0",
                    p.ProgramId, p.ProgramName.Trim(), CoachService.Nz(p.Description), p.DurationWeeks, p.Fee, p.MaxSlots);
            }
            s.Commit();
        }

        public static void SetActive(int programId, bool active)
        {
            Session.Require(Perm.ManagePrograms);
            DbSession.X("UPDATE Programs SET IsActive = @p1 WHERE ProgramID = @p0", programId, active);
        }

        public static DataTable Weeks(int programId) =>
            DbSession.Q("SELECT ProgramPlanID, ProgramID, WeekNo, Title, Details FROM ProgramPlans WHERE ProgramID = @p0 ORDER BY WeekNo", programId);

        public static ProgramWeek GetWeek(int planId)
        {
            var r = DbSession.R("SELECT * FROM ProgramPlans WHERE ProgramPlanID = @p0", planId);
            if (r == null) return null;
            return new ProgramWeek
            {
                ProgramPlanId = Db.I(r["ProgramPlanID"]),
                ProgramId = Db.I(r["ProgramID"]),
                WeekNo = Db.I(r["WeekNo"]),
                Title = Db.S(r["Title"]),
                Details = Db.S(r["Details"]),
            };
        }

        public static void SaveWeek(ProgramWeek w)
        {
            Session.Require(Perm.ManagePrograms);
            if (string.IsNullOrWhiteSpace(w.Title)) throw new ValidationException("Plan title is required.");
            if (w.WeekNo < 1) throw new ValidationException("Week number must be at least 1.");

            using var s = new DbSession(true);
            var prog = s.Row("SELECT DurationWeeks FROM Programs WHERE ProgramID = @p0", w.ProgramId);
            if (prog == null) throw new ValidationException("Program not found.");
            int weeks = Db.I(prog["DurationWeeks"]);
            if (w.WeekNo > weeks) throw new ValidationException("This program only runs for " + weeks + " week(s).");
            if (s.Scalar("SELECT 1 FROM ProgramPlans WHERE ProgramID = @p0 AND WeekNo = @p1 AND ProgramPlanID <> @p2", w.ProgramId, w.WeekNo, w.ProgramPlanId) != null)
                throw new ValidationException("Week " + w.WeekNo + " already has a plan.");

            if (w.ProgramPlanId == 0)
                s.Exec("INSERT INTO ProgramPlans(ProgramID, WeekNo, Title, Details) VALUES (@p0,@p1,@p2,@p3)",
                    w.ProgramId, w.WeekNo, w.Title.Trim(), CoachService.Nz(w.Details));
            else
                s.Exec("UPDATE ProgramPlans SET WeekNo=@p1, Title=@p2, Details=@p3 WHERE ProgramPlanID=@p0",
                    w.ProgramPlanId, w.WeekNo, w.Title.Trim(), CoachService.Nz(w.Details));
            s.Commit();
        }

        public static void DeleteWeek(int planId)
        {
            Session.Require(Perm.ManagePrograms);
            DbSession.X("DELETE FROM ProgramPlans WHERE ProgramPlanID = @p0", planId);
        }

        public static DataTable Schedules(int? programId = null) =>
            DbSession.Q(@"SELECT sc.ScheduleID, sc.ProgramID, p.ProgramName, sc.CoachID, c.FullName AS CoachName,
                                 sc.[DayOfWeek], sc.StartTime, sc.EndTime, sc.MaxSlots,
                                 (SELECT COUNT(*) FROM ProgramEnrollments e WHERE e.ScheduleID = sc.ScheduleID AND e.Status = 'Active') AS Enrolled
                          FROM ProgramSchedules sc
                          JOIN Programs p ON p.ProgramID = sc.ProgramID
                          JOIN Coaches c ON c.CoachID = sc.CoachID " +
                        (programId.HasValue ? "WHERE sc.ProgramID = @p0 " : "") +
                        @"ORDER BY p.ProgramName,
                                   CASE sc.[DayOfWeek] WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 WHEN 'Thursday' THEN 4
                                                       WHEN 'Friday' THEN 5 WHEN 'Saturday' THEN 6 ELSE 7 END, sc.StartTime",
                        programId.HasValue ? new object[] { programId.Value } : new object[0]);

        public static ProgramSchedule GetSchedule(int scheduleId)
        {
            var r = DbSession.R("SELECT * FROM ProgramSchedules WHERE ScheduleID = @p0", scheduleId);
            if (r == null) return null;
            return new ProgramSchedule
            {
                ScheduleId = Db.I(r["ScheduleID"]),
                ProgramId = Db.I(r["ProgramID"]),
                CoachId = Db.I(r["CoachID"]),
                Day = Db.S(r["DayOfWeek"]),
                StartTime = Db.S(r["StartTime"]),
                EndTime = Db.S(r["EndTime"]),
                MaxSlots = Db.I(r["MaxSlots"]),
            };
        }

        private static bool TryTime(string text, out DateTime t) =>
            DateTime.TryParseExact(text ?? "", "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out t);

        public static void ValidateSchedule(ProgramSchedule x)
        {
            if (x.ProgramId <= 0) throw new ValidationException("Select a program.");
            if (x.CoachId <= 0) throw new ValidationException("Select a coach.");
            if (Array.IndexOf(Days, x.Day) < 0) throw new ValidationException("Select a day of the week.");
            if (!TryTime(x.StartTime, out DateTime start) || !TryTime(x.EndTime, out DateTime end))
                throw new ValidationException("Start and end time must be in HH:mm format.");
            if (end <= start) throw new ValidationException("End time must be later than the start time.");
            if (x.MaxSlots < 1 || x.MaxSlots > 200) throw new ValidationException("Slots must be between 1 and 200.");
        }

        public static void SaveSchedule(ProgramSchedule x)
        {
            Session.Require(Perm.ManagePrograms);
            ValidateSchedule(x);
            using var s = new DbSession(true);

            var prog = s.Row("SELECT IsActive FROM Programs WHERE ProgramID = @p0", x.ProgramId);
            if (prog == null) throw new ValidationException("Program not found.");
            var coach = s.Row("SELECT IsActive FROM Coaches WHERE CoachID = @p0", x.CoachId);
            if (coach == null) throw new ValidationException("Coach not found.");
            if (Db.I(coach["IsActive"]) != 1) throw new ValidationException("This coach is inactive.");

            if (s.Scalar(@"SELECT 1 FROM ProgramSchedules WHERE CoachID = @p0 AND [DayOfWeek] = @p1 AND ScheduleID <> @p2
                           AND StartTime < @p4 AND EndTime > @p3", x.CoachId, x.Day, x.ScheduleId, x.StartTime, x.EndTime) != null)
                throw new ValidationException("This coach already has a class on " + x.Day + " that overlaps " + x.StartTime + "-" + x.EndTime + ".");

            if (x.ScheduleId == 0)
            {
                s.Exec("INSERT INTO ProgramSchedules(ProgramID, CoachID, [DayOfWeek], StartTime, EndTime, MaxSlots) VALUES (@p0,@p1,@p2,@p3,@p4,@p5)",
                    x.ProgramId, x.CoachId, x.Day, x.StartTime, x.EndTime, x.MaxSlots);
            }
            else
            {
                var cur = s.Row("SELECT ProgramID FROM ProgramSchedules WHERE ScheduleID = @p0", x.ScheduleId);
                if (cur == null) throw new ValidationException("Schedule not found.");
                int enrolled = Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM ProgramEnrollments WHERE ScheduleID = @p0 AND Status = 'Active'", x.ScheduleId));
                bool hasAny = s.Scalar("SELECT 1 FROM ProgramEnrollments WHERE ScheduleID = @p0", x.ScheduleId) != null;
                if (hasAny && Db.I(cur["ProgramID"]) != x.ProgramId)
                    throw new ValidationException("This schedule already has enrollments, so its program cannot be changed.");
                if (x.MaxSlots < enrolled)
                    throw new ValidationException("Slots cannot be lower than the " + enrolled + " member(s) currently enrolled.");
                s.Exec("UPDATE ProgramSchedules SET ProgramID=@p1, CoachID=@p2, [DayOfWeek]=@p3, StartTime=@p4, EndTime=@p5, MaxSlots=@p6 WHERE ScheduleID=@p0",
                    x.ScheduleId, x.ProgramId, x.CoachId, x.Day, x.StartTime, x.EndTime, x.MaxSlots);
            }
            s.Commit();
        }

        public static void DeleteSchedule(int scheduleId)
        {
            Session.Require(Perm.ManagePrograms);
            if (DbSession.V("SELECT 1 FROM ProgramEnrollments WHERE ScheduleID = @p0", scheduleId) != null)
                throw new ValidationException("This schedule has enrollment history and cannot be deleted.");
            DbSession.X("DELETE FROM ProgramSchedules WHERE ScheduleID = @p0", scheduleId);
        }
    }

    public static class EnrollmentService
    {
        public static readonly string[] AttendanceStatuses = { "Present", "Absent" };

        public static void CompleteExpired() =>
            DbSession.X("UPDATE ProgramEnrollments SET Status = 'Completed' WHERE Status = 'Active' AND EndDate < @p0", DateTime.Today);

        public static DataTable List(string status = null, int? programId = null)
        {
            CompleteExpired();
            var where = new List<string>();
            var args = new List<object>();
            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                where.Add("e.Status = @p" + args.Count);
                args.Add(status);
            }
            if (programId.HasValue)
            {
                where.Add("e.ProgramID = @p" + args.Count);
                args.Add(programId.Value);
            }
            return DbSession.Q(@"SELECT e.EnrollmentID, e.MemberID, m.FullName AS MemberName, p.ProgramName, c.FullName AS CoachName,
                                        sc.[DayOfWeek] + ' ' + sc.StartTime + '-' + sc.EndTime AS Schedule,
                                        e.StartDate, e.EndDate, e.Status, i.InvoiceNo, i.Status AS InvoiceStatus,
                                        (SELECT COUNT(*) FROM ProgramAttendance a WHERE a.EnrollmentID = e.EnrollmentID AND a.Status = 'Present') AS Attended
                                 FROM ProgramEnrollments e
                                 JOIN Members m ON m.MemberID = e.MemberID
                                 JOIN Programs p ON p.ProgramID = e.ProgramID
                                 JOIN ProgramSchedules sc ON sc.ScheduleID = e.ScheduleID
                                 JOIN Coaches c ON c.CoachID = sc.CoachID
                                 LEFT JOIN Invoices i ON i.InvoiceID = e.InvoiceID " +
                               (where.Count > 0 ? "WHERE " + string.Join(" AND ", where) + " " : "") +
                               "ORDER BY e.EnrollmentID DESC", args.ToArray());
        }

        public static DataTable OpenSchedules(int programId) =>
            DbSession.Q(@"SELECT sc.ScheduleID, sc.[DayOfWeek], sc.StartTime, sc.EndTime, c.FullName AS CoachName, sc.MaxSlots,
                                 sc.MaxSlots - (SELECT COUNT(*) FROM ProgramEnrollments e WHERE e.ScheduleID = sc.ScheduleID AND e.Status = 'Active') AS SlotsLeft
                          FROM ProgramSchedules sc JOIN Coaches c ON c.CoachID = sc.CoachID
                          WHERE sc.ProgramID = @p0 AND c.IsActive = 1
                          ORDER BY CASE sc.[DayOfWeek] WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 WHEN 'Thursday' THEN 4
                                                       WHEN 'Friday' THEN 5 WHEN 'Saturday' THEN 6 ELSE 7 END, sc.StartTime", programId);

        public static EnrollmentResult Enroll(string memberId, int scheduleId, DateTime startDate, decimal discountPercent)
        {
            Session.Require(Perm.EnrollPrograms);
            if (string.IsNullOrWhiteSpace(memberId)) throw new ValidationException("Select a member.");
            if (scheduleId <= 0) throw new ValidationException("Select a schedule.");
            if (startDate.Date < DateTime.Today) throw new ValidationException("Start date cannot be in the past.");
            BillingService.ValidateDiscount(discountPercent);

            using var s = new DbSession(true);

            var m = s.Row("SELECT AccountStatus FROM Members WHERE MemberID = @p0", memberId);
            if (m == null) throw new ValidationException("Member " + memberId + " was not found.");
            if (Db.S(m["AccountStatus"]) != "Active") throw new ValidationException("This member's account is inactive.");

            var ms = MembershipService.Latest(s, memberId);
            if (ms == null || ms.State != MembershipState.Active)
                throw new ValidationException("Only members with an active membership can join a program. Register or renew the membership first.");

            var sc = s.Row(@"SELECT sc.ScheduleID, sc.ProgramID, sc.MaxSlots, p.DurationWeeks, p.Fee, p.MaxSlots AS ProgramSlots, p.IsActive
                             FROM ProgramSchedules sc JOIN Programs p ON p.ProgramID = sc.ProgramID WHERE sc.ScheduleID = @p0", scheduleId);
            if (sc == null) throw new ValidationException("Schedule not found.");
            if (Db.I(sc["IsActive"]) != 1) throw new ValidationException("This program is not accepting new enrollments.");
            int programId = Db.I(sc["ProgramID"]);

            int inSchedule = Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM ProgramEnrollments WHERE ScheduleID = @p0 AND Status = 'Active'", scheduleId));
            if (inSchedule >= Db.I(sc["MaxSlots"])) throw new ValidationException("This schedule is already full.");
            int inProgram = Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM ProgramEnrollments WHERE ProgramID = @p0 AND Status = 'Active'", programId));
            if (inProgram >= Db.I(sc["ProgramSlots"])) throw new ValidationException("This program is already full.");

            if (s.Scalar("SELECT 1 FROM ProgramEnrollments WHERE MemberID = @p0 AND ProgramID = @p1 AND Status = 'Active'", memberId, programId) != null)
                throw new ValidationException("This member is already enrolled in this program.");

            DateTime end = startDate.Date.AddDays(Db.I(sc["DurationWeeks"]) * 7 - 1);
            if (ms.ExpirationDate.Date < end)
                throw new ValidationException("The membership expires on " + ms.ExpirationDate.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) +
                    ", before the program ends on " + end.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) + ". Renew the membership first.");

            decimal fee = Db.ToDec(sc["Fee"]);
            decimal discount = BillingService.DiscountAmount(fee, discountPercent);
            int invoiceId = BillingService.CreateInvoice(s, memberId, ms.MembershipId, "Program", startDate.Date, end, fee, discount, 0m);

            long enrollmentId = s.Insert(@"INSERT INTO ProgramEnrollments(MemberID, ScheduleID, ProgramID, EnrolledBy, EnrollDate, StartDate, EndDate, Status, InvoiceID)
                                           VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,'Active',@p7)",
                memberId, scheduleId, programId, Session.UserId == 0 ? (object)null : Session.UserId, DateTime.Today, startDate.Date, end, invoiceId);

            var inv = s.Row("SELECT InvoiceNo, TotalDue FROM Invoices WHERE InvoiceID = @p0", invoiceId);
            s.Commit();
            return new EnrollmentResult
            {
                EnrollmentId = (int)enrollmentId,
                InvoiceNo = Db.S(inv["InvoiceNo"]),
                TotalDue = Db.ToDec(inv["TotalDue"]),
                EndDate = end,
            };
        }

        public static bool Cancel(int enrollmentId, string reason)
        {
            Session.Require(Perm.EnrollPrograms);
            if (string.IsNullOrWhiteSpace(reason)) throw new ValidationException("A reason is required.");
            using var s = new DbSession(true);
            var e = s.Row("SELECT Status, InvoiceID FROM ProgramEnrollments WHERE EnrollmentID = @p0", enrollmentId);
            if (e == null) throw new ValidationException("Enrollment not found.");
            if (Db.S(e["Status"]) != "Active") throw new ValidationException("Only active enrollments can be cancelled.");

            s.Exec("UPDATE ProgramEnrollments SET Status = 'Cancelled', Notes = @p1 WHERE EnrollmentID = @p0", enrollmentId, "Cancelled: " + reason.Trim());

            bool voided = false;
            if (e["InvoiceID"] != DBNull.Value)
            {
                int invoiceId = Db.I(e["InvoiceID"]);
                var inv = s.Row("SELECT Status FROM Invoices WHERE InvoiceID = @p0", invoiceId);
                if (inv != null && Db.S(inv["Status"]) == "Unpaid")
                {
                    s.Exec("UPDATE Invoices SET Status = 'Voided', VoidReason = @p1 WHERE InvoiceID = @p0", invoiceId,
                        "Program enrollment cancelled: " + reason.Trim());
                    voided = true;
                }
            }
            s.Commit();
            return voided;
        }

        public static void Complete(int enrollmentId)
        {
            Session.Require(Perm.EnrollPrograms);
            using var s = new DbSession(true);
            var e = s.Row("SELECT Status FROM ProgramEnrollments WHERE EnrollmentID = @p0", enrollmentId);
            if (e == null) throw new ValidationException("Enrollment not found.");
            if (Db.S(e["Status"]) != "Active") throw new ValidationException("Only active enrollments can be completed.");
            s.Exec("UPDATE ProgramEnrollments SET Status = 'Completed' WHERE EnrollmentID = @p0", enrollmentId);
            s.Commit();
        }

        public static DataTable Attendance(int enrollmentId) =>
            DbSession.Q("SELECT AttendanceID, SessionDate, Status, Notes FROM ProgramAttendance WHERE EnrollmentID = @p0 ORDER BY SessionDate DESC", enrollmentId);

        public static void Mark(int enrollmentId, DateTime date, string status, string notes)
        {
            Session.Require(Perm.EnrollPrograms);
            if (Array.IndexOf(AttendanceStatuses, status) < 0) throw new ValidationException("Select Present or Absent.");

            using var s = new DbSession(true);
            var e = s.Row("SELECT StartDate, EndDate, Status FROM ProgramEnrollments WHERE EnrollmentID = @p0", enrollmentId);
            if (e == null) throw new ValidationException("Enrollment not found.");
            if (Db.S(e["Status"]) != "Active") throw new ValidationException("Attendance can only be recorded for active enrollments.");
            if (date.Date > DateTime.Today) throw new ValidationException("Attendance cannot be recorded for a future date.");
            if (date.Date < Db.ToDate(e["StartDate"]) || date.Date > Db.ToDate(e["EndDate"]))
                throw new ValidationException("That date is outside the program period.");

            object existing = s.Scalar("SELECT AttendanceID FROM ProgramAttendance WHERE EnrollmentID = @p0 AND SessionDate = @p1", enrollmentId, date.Date);
            if (existing != null)
                s.Exec("UPDATE ProgramAttendance SET Status = @p1, Notes = @p2 WHERE AttendanceID = @p0", Convert.ToInt32(existing), status, CoachService.Nz(notes));
            else
                s.Exec("INSERT INTO ProgramAttendance(EnrollmentID, SessionDate, Status, Notes) VALUES (@p0,@p1,@p2,@p3)",
                    enrollmentId, date.Date, status, CoachService.Nz(notes));
            s.Commit();
        }

        public static void RemoveAttendance(int attendanceId)
        {
            Session.Require(Perm.EnrollPrograms);
            DbSession.X("DELETE FROM ProgramAttendance WHERE AttendanceID = @p0", attendanceId);
        }
    }
}