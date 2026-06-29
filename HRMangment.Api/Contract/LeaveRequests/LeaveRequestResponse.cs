using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Contract.LeaveRequests
{
    public class LeaveRequestResponse
    {
        public Guid Id { get; set; }
        public EmployeeBriefResponse Employee { get; set; } = new();
        public string LeaveType { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? Reason { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? DecisionAt { get; set; }
        public string? DecisionNote { get; set; }
    }
}