namespace HRMangment.Api.Contract.LeaveRequests
{
    public class EmployeeLeaveSummaryResponse
    {
        public Guid EmployeeId { get; set; }
        public DateTime? LastApprovedFromDate { get; set; }
        public DateTime? LastApprovedToDate { get; set; }
        public string? LastApprovedLeaveType { get; set; }
    }
}