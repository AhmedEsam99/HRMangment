using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.Employee;
using HRMangment.Api.Contracte.Employee;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Services.MyEmployee
{
    public interface IEmployeeService
    {
        Task<PagedResult<EmployeeResponse>> GetAllAsync(
            string? search = null,
            string? status = null,
            string? departmentName = null,
            int pageNumber = 1,
            int pageSize = 8,
            CancellationToken cancellationToken = default);

        Task<EmployeeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        // ✅ JSON
        Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default);

        Task<EmployeeResponse> UpdateAsync(UpdateEmployeeRequest request, CancellationToken cancellationToken = default);

        // ✅ FormData + Upload
        Task<EmployeeResponse> CreateWithFilesAsync(CreateEmployeeFormRequest request, CancellationToken cancellationToken = default);

        Task<EmployeeResponse> UpdateWithFilesAsync(UpdateEmployeeFormRequest request, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IEnumerable<ExpiringDocumentResponse>> GetExpiringDocumentsAsync(
            int days = 30,
            CancellationToken cancellationToken = default);

        Task<DashboardCountsResponse> GetDashboardCountsAsync(CancellationToken cancellationToken = default);

        Task<PagedResult<ExpiringDocumentUiResponse>> GetUrgentDocumentsAsync(
            int pageNumber = 1,
            int pageSize = 8,
            CancellationToken cancellationToken = default);

        public Task<PagedResult<ExpiringDocumentUiResponse>> GetLowDocumentsAsync(
    int pageNumber = 1,
    int pageSize = 8,
    CancellationToken cancellationToken = default);
    }
}