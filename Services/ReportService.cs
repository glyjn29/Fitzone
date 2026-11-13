using System.Data;
using FitZoneGym.Data;

namespace FitZoneGym.Services
{
    public class ReportResult
    {
        public DataTable Data;
        public string Summary;
    }

    public static class ReportService
    {
        public static ReportResult Generate(string type, DateTime from, DateTime to)
        {
            Session.Require(Perm.ViewReports);
            if (to.Date < from.Date) throw new ValidationException("The report end date is earlier than the start date. Please correct the date range.");

            string f = Db.D(from), t = Db.D(to);
            DataTable d; string summary;
            switch (type)
            {
                case "Revenue Report":
                    d = DbSession.Q(@"
SELECT p.PaymentDate AS [Date], COUNT(*) AS Payments, SUM(p.Amount) AS Amount
FROM Payments p JOIN Invoices i ON i.InvoiceID = p.InvoiceID
WHERE p.PaymentDate BETWEEN @p0 AND @p1 AND i.Status <> 'Voided'
GROUP BY p.PaymentDate ORDER BY p.PaymentDate", f, t);
                    summary = "Revenue received: " + Money(Sum(d, "Amount")) + "  |  Payments: " + SumInt(d, "Payments") +
                              "  |  Invoiced in period: " + Money(Db.ToDec(DbSession.V("SELECT ISNULL(SUM(TotalDue),0) FROM Invoices WHERE Status <> 'Voided' AND InvoiceDate BETWEEN @p0 AND @p1", f, t)));
                    break;

                case "Payment Report":
                    d = DbSession.Q(@"
SELECT p.PaymentDate AS [Date], i.InvoiceNo AS Invoice, m.FullName AS Member, p.Method, p.ReferenceNumber AS Reference, p.Amount
FROM Payments p JOIN Invoices i ON i.InvoiceID = p.InvoiceID JOIN Members m ON m.MemberID = i.MemberID
WHERE p.PaymentDate BETWEEN @p0 AND @p1 ORDER BY p.PaymentDate, p.PaymentID", f, t);
                    summary = "Payments: " + d.Rows.Count + "  |  Total received: " + Money(Sum(d, "Amount"));
                    break;

                case "Membership Report":
                    d = DbSession.Q(@"
SELECT m.MemberID AS [Member ID], m.FullName AS Member, p.PlanName AS [Plan], ms.StartDate AS [Start], ms.ExpirationDate AS Expiration, ms.Status AS Stored
FROM Memberships ms JOIN Members m ON m.MemberID = ms.MemberID JOIN MembershipPlans p ON p.PlanID = ms.PlanID
WHERE ms.StartDate <= @p1 AND ms.ExpirationDate >= @p0 ORDER BY m.MemberID", f, t);
                    d.Columns.Add("Status", typeof(string));
                    foreach (DataRow r in d.Rows)
                        r["Status"] = Membership.ComputeState(Db.S(r["Stored"]), Db.ToDate(r["Start"]), Db.ToDate(r["Expiration"])).ToString();
                    d.Columns.Remove("Stored");
                    summary = "Memberships overlapping the period: " + d.Rows.Count;
                    break;

                case "Renewal Report":
                    d = DbSession.Q(@"
SELECT r.TransactionDate AS [Date], m.FullName AS Member, p.PlanName AS [Plan], r.PreviousExpiration AS [Previous Expiry],
       r.NewExpiration AS [New Expiry], i.TotalDue AS Charged,
       ISNULL((SELECT SUM(Amount) FROM Payments WHERE InvoiceID = i.InvoiceID),0) AS Paid, i.Status
FROM Renewals r JOIN Memberships ms ON ms.MembershipID = r.MembershipID JOIN Members m ON m.MemberID = ms.MemberID
JOIN MembershipPlans p ON p.PlanID = r.PlanID LEFT JOIN Invoices i ON i.InvoiceID = r.InvoiceID
WHERE r.TransactionDate BETWEEN @p0 AND @p1 ORDER BY r.TransactionDate", f, t);
                    summary = "Renewals: " + d.Rows.Count + "  |  Charged: " + Money(Sum(d, "Charged")) + "  |  Paid: " + Money(Sum(d, "Paid"));
                    break;

                case "Walk-In Report":
                    d = DbSession.Q(@"
SELECT SUBSTRING(TimeIn,1,10) AS [Date], ClientName AS Client, SUBSTRING(TimeIn,12,5) AS [Time In], SUBSTRING(TimeOut,12,5) AS [Time Out],
       HoursCharged AS Hours, RatePerHour AS Rate, Amount, PaymentMethod AS Method
FROM WalkInVisits WHERE Status = 'Completed' AND SUBSTRING(TimeIn,1,10) BETWEEN @p0 AND @p1 ORDER BY VisitID", f, t);
                    summary = "Walk-in visits: " + d.Rows.Count + "  |  Hours billed: " + SumInt(d, "Hours") + "  |  Total collected: " + Money(Sum(d, "Amount"));
                    break;

                default:
                    throw new ValidationException("Select a report type.");
            }
            return new ReportResult { Data = d, Summary = summary };
        }

        public static string Money(decimal v) => "₱" + v.ToString("N2");

        private static decimal Sum(DataTable d, string col)
        {
            decimal total = 0m;
            foreach (DataRow r in d.Rows) total += Db.ToDec(r[col]);
            return total;
        }

        private static int SumInt(DataTable d, string col)
        {
            int total = 0;
            foreach (DataRow r in d.Rows) total += Db.I(r[col]);
            return total;
        }
    }
}
