using FitZoneGym.Data;

namespace FitZoneGym.Services
{
    public static class MembershipPause
    {
        public static string SetPaused(string memberId, bool pause)
        {
            Session.Require(Perm.RegisterMembers);

            using var s = new DbSession(true);
            var ms = MembershipService.Latest(s, memberId);
            if (ms == null) throw new ValidationException("This member has no membership.");

            if (pause)
            {
                if (ms.StoredStatus == "Frozen") return "The membership is already paused.";
                if (ms.State == MembershipState.Expired)
                    throw new ValidationException("An expired membership cannot be paused. Renew it first.");

                s.Exec("UPDATE Memberships SET Status='Frozen', PausedOn=@p1 WHERE MembershipID=@p0", ms.MembershipId, DateTime.Today);
                s.Commit();
                return "Membership paused.";
            }

            if (ms.StoredStatus != "Frozen") return "The membership is already active.";

            DateTime newExp = Resume(s, ms);
            s.Commit();
            int days = (newExp - ms.ExpirationDate).Days;
            return "Membership resumed. Expiration extended by " + days + " day(s) to " + newExp.ToString("MMM d, yyyy") + ".";
        }

        public static int PausedDays(DbSession s, Membership ms)
        {
            if (ms.StoredStatus != "Frozen") return 0;
            object v = s.Scalar("SELECT PausedOn FROM Memberships WHERE MembershipID = @p0", ms.MembershipId);
            DateTime pausedOn = v == null ? DateTime.Today : Db.ToDate(v);
            return Math.Max(0, (DateTime.Today - pausedOn.Date).Days);
        }

        public static DateTime Resume(DbSession s, Membership ms)
        {
            DateTime newExp = ms.ExpirationDate.AddDays(PausedDays(s, ms));
            s.Exec("UPDATE Memberships SET Status='Active', ExpirationDate=@p1, PausedOn=NULL WHERE MembershipID=@p0", ms.MembershipId, newExp);
            return newExp;
        }
    }
}
