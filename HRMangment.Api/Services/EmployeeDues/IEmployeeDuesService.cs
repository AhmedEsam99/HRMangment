using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.EmployeeDues;

namespace HRMangment.Api.Services.EmployeeDues
{
    public interface IEmployeeDuesService
    {
        Task<EmployeeDuesDashboardResponse> DashboardAsync(CancellationToken ct = default);

        Task<PagedResult<EmployeeDueRequestResponse>> ListEmployeesAsync(
    string? search,
    Guid? departmentId,
    string? status,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default);

        Task<EmployeeDueRequestResponse> CreateAsync(
            CreateEmployeeDueRequestRequest request,
            string createdByUserId,
            CancellationToken ct = default);

        Task<bool> UpdateStatusAsync(Guid id, string status, string updatedByUserId, CancellationToken ct = default);

        Task<PagedResult<EmployeeDueRequestResponse>> EmployeeDetailsAsync(
            Guid employeeId,
            string? status,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default);
    }
}