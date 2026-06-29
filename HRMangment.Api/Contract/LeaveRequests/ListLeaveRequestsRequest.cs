using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Contract.LeaveRequests
{
    public class ListLeaveRequestsRequest
    {
        public string? Search { get; set; }
        public string? Status { get; set; } // optional
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 8;
    }
}