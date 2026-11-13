namespace FitZoneGym
{
    public class Coach
    {
        public int CoachId { get; set; }
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Specialty { get; set; }
        public bool IsActive { get; set; } = true;

        public override string ToString() => FullName;
    }

    public class GymProgram
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; }
        public string Description { get; set; }
        public int DurationWeeks { get; set; } = 4;
        public decimal Fee { get; set; }
        public int MaxSlots { get; set; } = 20;
        public bool IsActive { get; set; } = true;

        public override string ToString() => ProgramName;
    }

    public class ProgramWeek
    {
        public int ProgramPlanId { get; set; }
        public int ProgramId { get; set; }
        public int WeekNo { get; set; } = 1;
        public string Title { get; set; }
        public string Details { get; set; }
    }

    public class ProgramSchedule
    {
        public int ScheduleId { get; set; }
        public int ProgramId { get; set; }
        public int CoachId { get; set; }
        public string Day { get; set; } = "Monday";
        public string StartTime { get; set; } = "08:00";
        public string EndTime { get; set; } = "09:00";
        public int MaxSlots { get; set; } = 10;
    }

    public class EnrollmentResult
    {
        public int EnrollmentId { get; set; }
        public string InvoiceNo { get; set; }
        public decimal TotalDue { get; set; }
        public DateTime EndDate { get; set; }
    }
}
