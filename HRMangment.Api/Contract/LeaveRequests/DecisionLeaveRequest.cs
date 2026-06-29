using System.ComponentModel.DataAnnotations;

namespace HRMangment.Api.Contract.LeaveRequests
{
    public class DecisionLeaveRequest
    {
        public Guid LeaveRequestId { get; set; }
        public string? Notes { get; set; }
    }
}