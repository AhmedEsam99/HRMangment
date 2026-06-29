namespace HRMangment.Api.Contract.EmployeeWarnings
{
    public class EmployeeWarningResponse
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? ActionTaken { get; set; }
        public decimal? DeductionAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
