using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.EmployeeWarnings;

namespace HRMangment.Api.Services.EmployeeWarnings
{
    public interface IEmployeeWarningsService
    {
        Task<PagedResult<EmployeeWarningsGroupResponse>> GetGroupedAsync(string? search, int pageNumber, int pageSize, CancellationToken ct);

        Task<object> CreateAsync(CreateEmployeeWarningRequest request, CancellationToken ct);

        Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    }
}