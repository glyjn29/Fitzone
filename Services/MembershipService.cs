using System.Data;
using FitZoneGym.Data;

namespace FitZoneGym.Services
{
    public class RenewalPreview
    {
        public DateTime PreviousExpiration, NewStart, NewExpiration;
        public decimal Fee;
        public bool ExtendsFromPrevious;
    }

    public static class MembershipService
    {
        public static Membership Latest(DbSession s, string memberId)
        {
            var r = s.Row("SELECT TOP 1 * FROM Memberships WHERE MemberID = @p0 AND Status <> 'Cancelled' ORDER BY ExpirationDate DESC, MembershipID DESC", memberId);
            return r == null ? null : FromRow(r);
        }

        public static Membership Latest(string memberId) { using var s = new DbSession(); return Latest(s, memberId); }

        public static Membership FromRow(DataRow r) => new Membership
        {
            MembershipId = Db.I(r["MembershipID"]),
            MemberId = Db.S(r["MemberID"]),
            PlanId = Db.I(r["PlanID"]),
            StartDate = Db.ToDate(r["StartDate"]),
            ExpirationDate = Db.ToDate(r["ExpirationDate"]),
            StoredStatus = Db.S(r["Status"]),
        };

        private static void RequireActiveMember(DbSession s, string memberId)
        {
            var m = s.Row("SELECT AccountStatus FROM Members WHERE MemberID = @p0", memberId);
            if (m == null) throw new ValidationException("Member " + memberId + " was not found.");
            if (Db.S(m["AccountStatus"]) != "Active") throw new ValidationException("This member's account is inactive.");
        }

        private static MembershipPlan RequireActivePlan(DbSession s, int planId)
        {
            var r = s.Row("SELECT * FROM MembershipPlans WHERE PlanID = @p0", planId);
            if (r == null) throw new ValidationException("Select a membership plan.");
            var p = PlanService.FromRow(r);
            if (!p.IsActive) throw new ValidationException("Only active plans can be assigned to memberships.");
            return p;
        }

        public static string Register(string memberId, int planId, DateTime startDate, decimal discountPercent,
                                      decimal initialPayment, string method, string reference)
        {
            Session.Require(Perm.RegisterMembers);
            if (initialPayment > 0m) Session.Require(Perm.RecordPayments);
            BillingService.ValidateDiscount(discountPercent);

            using var s = new DbSession(true);
            RequireActiveMember(s, memberId);
            var plan = RequireActivePlan(s, planId);

            if (s.Scalar("SELECT 1 FROM Memberships WHERE MemberID = @p0 AND Status <> 'Cancelled'", memberId) != null)
                throw new ValidationException("This member already has a membership. Use Renew Membership instead.");
            if (startDate.Date < DateTime.Today.AddDays(-30))
                throw new ValidationException("Start date cannot be more than 30 days in the past.");

            DateTime exp = Membership.CalcExpiration(startDate, plan.DurationMonths);
            long msId = s.Insert("INSERT INTO Memberships(MemberID, PlanID, StartDate, ExpirationDate, Status) VALUES (@p0,@p1,@p2,@p3,'Active')",
                memberId, planId, startDate.Date, exp);

            decimal discount = BillingService.DiscountAmount(plan.Fee, discountPercent);
            int invId = BillingService.CreateInvoice(s, memberId, (int)msId, "Registration", startDate.Date, exp,
                plan.Fee, discount, 0m);

            if (initialPayment > 0m)
                PaymentService.ApplyPayment(s, new Payment { InvoiceId = invId, Amount = initialPayment, Method = method, ReferenceNumber = reference });

            string no = Db.S(s.Scalar("SELECT InvoiceNo FROM Invoices WHERE InvoiceID = @p0", invId));
            s.Commit();
            return no;
        }

        public static RenewalPreview PreviewRenewal(string memberId, int planId, DateTime renewalDate)
        {
            using var s = new DbSession();
            var cur = Latest(s, memberId);
            if (cur == null) throw new ValidationException("This member has no membership to renew. Use New Registration.");
            var plan = RequireActivePlan(s, planId);
            cur.ExpirationDate = cur.ExpirationDate.AddDays(MembershipPause.PausedDays(s, cur));

            int grace = Settings.GetInt("GracePeriodDays", 3);
            bool continuous = renewalDate.Date <= cur.ExpirationDate.Date.AddDays(grace);
            DateTime start = continuous ? cur.ExpirationDate.Date.AddDays(1) : renewalDate.Date;
            return new RenewalPreview
            {
                PreviousExpiration = cur.ExpirationDate,
                NewStart = start,
                NewExpiration = Membership.CalcExpiration(start, plan.DurationMonths),
                Fee = plan.Fee,
                ExtendsFromPrevious = continuous,
            };
        }

        public static string Renew(string memberId, int planId, DateTime renewalDate, decimal discountPercent,
                                  decimal initialPayment, string method, string reference)
        {
            Session.Require(Perm.RegisterMembers);
            if (initialPayment > 0m) Session.Require(Perm.RecordPayments);
            BillingService.ValidateDiscount(discountPercent);
            if (renewalDate.Date > DateTime.Today.AddDays(60)) throw new ValidationException("Renewal date is too far in the future.");

            using var s = new DbSession(true);
            RequireActiveMember(s, memberId);
            var plan = RequireActivePlan(s, planId);
            var cur = Latest(s, memberId);
            if (cur == null) throw new ValidationException("This member has no membership to renew. Use New Registration.");
            if (cur.StoredStatus == "Frozen")
            {
                MembershipPause.Resume(s, cur);
                cur = Latest(s, memberId);
            }

            int grace = Settings.GetInt("GracePeriodDays", 3);
            bool continuous = renewalDate.Date <= cur.ExpirationDate.Date.AddDays(grace);
            DateTime start = continuous ? cur.ExpirationDate.Date.AddDays(1) : renewalDate.Date;
            DateTime newExp = Membership.CalcExpiration(start, plan.DurationMonths);

            s.Exec("UPDATE Memberships SET PlanID=@p1, ExpirationDate=@p2, StartDate=@p3 WHERE MembershipID=@p0",
                cur.MembershipId, planId, newExp, continuous ? cur.StartDate : start);

            decimal discount = BillingService.DiscountAmount(plan.Fee, discountPercent);
            int invId = BillingService.CreateInvoice(s, memberId, cur.MembershipId, "Renewal", start, newExp,
                plan.Fee, discount, 0m);

            s.Exec(@"INSERT INTO Renewals(MembershipID, TransactionDate, PlanID, PreviousExpiration, NewExpiration, InvoiceID, ProcessedBy)
                     VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6)",
                cur.MembershipId, DateTime.Today, planId, cur.ExpirationDate, newExp, invId, Session.UserId == 0 ? (object)null : Session.UserId);

            if (initialPayment > 0m)
                PaymentService.ApplyPayment(s, new Payment { InvoiceId = invId, Amount = initialPayment, Method = method, ReferenceNumber = reference });

            string no = Db.S(s.Scalar("SELECT InvoiceNo FROM Invoices WHERE InvoiceID = @p0", invId));
            s.Commit();
            return no;
        }

        public static DataTable RenewalHistory(string memberId) => DbSession.Q(@"
SELECT r.TransactionDate, p.PlanName, r.PreviousExpiration, r.NewExpiration,
       i.TotalDue AS Charged, ISNULL((SELECT SUM(Amount) FROM Payments WHERE InvoiceID = i.InvoiceID),0) AS Paid, i.Status
FROM Renewals r JOIN Memberships ms ON ms.MembershipID = r.MembershipID
JOIN MembershipPlans p ON p.PlanID = r.PlanID LEFT JOIN Invoices i ON i.InvoiceID = r.InvoiceID
WHERE ms.MemberID = @p0 ORDER BY r.RenewalID DESC", memberId);
    }
}
