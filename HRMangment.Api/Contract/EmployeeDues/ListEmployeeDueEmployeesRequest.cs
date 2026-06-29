using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Contract.EmployeeDues
{
    public class ListEmployeeDueEmployeesRequest : PagedQueryRequest
    {
        public string? Status { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}