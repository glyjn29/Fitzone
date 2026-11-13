using System.Data;
using FitZoneGym.Data;

namespace FitZoneGym.Services
{
    public static class BillingService
    {
        public static void ValidateDiscount(decimal percent)
        {
            if (percent < 0m || percent > 100m) throw new ValidationException("Discount must be between 0% and 100%.");
            decimal limit = Settings.GetDecimal("MaxStaffDiscountPercent", 20m);
            if (percent > limit && !(Session.Current?.IsAdmin ?? false))
                throw new PermissionException("Discounts above " + limit.ToString("0.##") + "% must be authorized by an administrator.");
        }

        public static decimal DiscountAmount(decimal baseCharge, decimal percent) =>
            Math.Round(baseCharge * percent / 100m, 2, MidpointRounding.AwayFromZero);

        public static string NextInvoiceNo(DbSession s, DateTime date)
        {
            string prefix = "INV-" + date.Year + "-";
            object max = s.Scalar("SELECT MAX(TRY_CAST(SUBSTRING(InvoiceNo, @p1, 20) AS INT)) FROM Invoices WHERE InvoiceNo LIKE @p0",
                prefix + "%", prefix.Length + 1);
            return prefix + ((max == null ? 0 : Convert.ToInt32(max)) + 1).ToString("000");
        }

        public static int CreateInvoice(DbSession s, string memberId, int? membershipId, string kind, DateTime? billStart, DateTime? billEnd,
                                        decimal baseCharge, decimal discount, decimal additionalFees)
        {
            if (baseCharge < 0m || discount < 0m || additionalFees < 0m) throw new ValidationException("Invoice amounts cannot be negative.");
            if (discount > baseCharge) throw new ValidationException("Discount cannot exceed the base charge.");
            var inv = new Invoice { BaseCharge = baseCharge, Discount = discount, AdditionalFees = additionalFees };
            string no = NextInvoiceNo(s, DateTime.Today);

            long id = s.Insert(@"INSERT INTO Invoices(InvoiceNo, MembershipID, MemberID, Kind, InvoiceDate, BillingStart, BillingEnd,
                                   BaseCharge, Discount, AdditionalFees, TotalDue, Status, CreatedBy)
                                 VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,'Unpaid',@p11)",
                no, membershipId, memberId, kind, DateTime.Today, billStart, billEnd,
                baseCharge, discount, additionalFees, inv.TotalDue, Session.UserId == 0 ? (object)null : Session.UserId);

            if (inv.TotalDue == 0m) s.Exec("UPDATE Invoices SET Status = 'Paid' WHERE InvoiceID = @p0", id);
            return (int)id;
        }
    }

    public static class PaymentService
    {
        public static decimal PaidAmount(DbSession s, int invoiceId) => Db.ToDec(s.Scalar("SELECT ISNULL(SUM(Amount),0) FROM Payments WHERE InvoiceID = @p0", invoiceId));

        public static DataTable OpenInvoices(string memberId)
        {
            Session.Require(Perm.RecordPayments);
            return DbSession.Q(@"
SELECT i.InvoiceID, i.InvoiceNo, i.InvoiceDate, i.TotalDue, i.Status,
       ISNULL((SELECT SUM(Amount) FROM Payments WHERE InvoiceID = i.InvoiceID),0) AS Paid
FROM Invoices i WHERE i.MemberID = @p0 AND i.Status IN ('Unpaid','Partially Paid') ORDER BY i.InvoiceID", memberId);
        }

        public static DataTable History(int invoiceId) =>
            DbSession.Q("SELECT PaymentID, PaymentDate, Amount, Method, ReferenceNumber FROM Payments WHERE InvoiceID = @p0 ORDER BY PaymentID", invoiceId);

        public static void Validate(Payment p, decimal balance)
        {
            if (p.Amount <= 0m) throw new ValidationException("Payment amount must be greater than zero.");
            if (decimal.Round(p.Amount, 2) != p.Amount) throw new ValidationException("Payment amount can have at most 2 decimal places.");
            if (p.Amount > balance)
                throw new ValidationException("Payment (" + p.Amount.ToString("N2") + ") exceeds the remaining balance (" + balance.ToString("N2") + ").");
            if (p.PaymentDate.Date > DateTime.Today) throw new ValidationException("Payment date cannot be in the future.");
            if (string.IsNullOrWhiteSpace(p.Method)) throw new ValidationException("Select a payment method.");
            if (p.Method != "Cash" && Settings.GetBool("RequireReferenceForNonCash", true) && string.IsNullOrWhiteSpace(p.ReferenceNumber))
                throw new ValidationException("A reference number is required for " + p.Method + " payments.");
        }

        public static decimal Record(Payment p)
        {
            Session.Require(Perm.RecordPayments);
            using var s = new DbSession(true);
            decimal balance = ApplyPayment(s, p);
            s.Commit();
            return balance;
        }

        public static decimal ApplyPayment(DbSession s, Payment p)
        {
            var inv = s.Row("SELECT InvoiceNo, TotalDue, Status FROM Invoices WHERE InvoiceID = @p0", p.InvoiceId);
            if (inv == null) throw new ValidationException("Invoice not found.");
            string status = Db.S(inv["Status"]);
            if (status == "Voided") throw new ValidationException("This invoice has been voided.");
            if (status == "Paid") throw new ValidationException("This invoice is already fully paid.");

            decimal total = Db.ToDec(inv["TotalDue"]);
            decimal paid = PaidAmount(s, p.InvoiceId);
            decimal balance = new Invoice { BaseCharge = total }.BalanceAfter(paid);
            Validate(p, balance);

            s.Exec("INSERT INTO Payments(InvoiceID, Amount, PaymentDate, Method, ReferenceNumber, ReceivedBy) VALUES (@p0,@p1,@p2,@p3,@p4,@p5)",
                p.InvoiceId, p.Amount, p.PaymentDate, p.Method,
                string.IsNullOrWhiteSpace(p.ReferenceNumber) ? null : p.ReferenceNumber.Trim(),
                Session.UserId == 0 ? (object)null : Session.UserId);

            decimal newPaid = paid + p.Amount;
            s.Exec("UPDATE Invoices SET Status = @p1 WHERE InvoiceID = @p0", p.InvoiceId, Invoice.StatusFor(total, newPaid));
            return new Invoice { BaseCharge = total }.BalanceAfter(newPaid);
        }
    }
}
