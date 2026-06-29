using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.LeaveRequests;

namespace HRMangment.Api.Services.LeaveRequests
{
    public interface ILeaveRequestsService
    {
        Task<PagedResult<object>> ListAsync(string? search, string? status, int pageNumber, int pageSize, CancellationToken ct);

        Task<object> CreateAsync(CreateLeaveRequest request, CancellationToken ct);

        Task<object> UpdateAsync(UpdateLeaveRequest request, CancellationToken ct);

        Task<bool> DeleteAsync(Guid id, CancellationToken ct);

        Task<EmployeeLeaveSummaryResponse> GetEmployeeLeaveSummaryAsync(EmployeeSummaryRequest request, CancellationToken ct = default);
    }
}