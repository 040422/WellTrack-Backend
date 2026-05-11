namespace WellTrack.Services.Engagement.Application.DTOs
{
    /// <summary>
    /// An employee flagged as at-risk: Low engagement level AND score not improving
    /// (current score ≤ previous score, or no improvement recorded).
    /// </summary>
    public class AtRiskDto
    {
        public Guid     EmployeeId            { get; set; }
        public decimal  TotalScore            { get; set; }
        public decimal? PreviousScore         { get; set; }
        public string   EngagementLevel       { get; set; } = "Low";
        public Guid     ProgramId             { get; set; }  // worst-performing program
        public int      DaysSinceCalculated   { get; set; }
    }
}
