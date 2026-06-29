using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.EmployeeContracts;

namespace HRMangment.Api.Services.EmployeeContracts
{
    public interface IEmployeeContractsService
    {
        Task<PagedResult<object>> ListAsync(string? search, int pageNumber, int pageSize, CancellationToken ct);

        Task<Guid> UploadAsync(CreateEmployeeContractRequest request, CancellationToken ct);

        Task<(string contentType, string fileName, string physicalPath)> GetDownloadInfoAsync(Guid id, CancellationToken ct);

        Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    }
}