using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Contract.LeaveRequests
{
    public class UpdateLeaveRequest
    {
        public Guid Id { get; set; }

        public string? LeaveType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Reason { get; set; }
        public string? DecisionNotes { get; set; }

        public List<UploadEmployeeDocumentFormItem> Documents { get; set; } = new();
    }
}