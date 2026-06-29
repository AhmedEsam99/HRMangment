using HRMangment.Api.Contract.Common;
using System.ComponentModel.DataAnnotations;

namespace HRMangment.Api.Contract.LeaveRequests
{
    public class CreateLeaveRequest
    {
        public Guid EmployeeId { get; set; }
        public string LeaveType { get; set; } = default!;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? Reason { get; set; }
        public string? DecisionNotes { get; set; }

        public List<UploadEmployeeDocumentFormItem>? Documents { get; set; }
    }
}