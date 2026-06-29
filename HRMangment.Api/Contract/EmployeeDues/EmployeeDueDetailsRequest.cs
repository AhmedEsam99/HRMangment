using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Contract.EmployeeDues
{
    public class EmployeeDueDetailsRequest : PagedQueryRequest
    {
        public Guid EmployeeId { get; set; }
        public string? Status { get; set; }
    }
}