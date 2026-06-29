using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Services.EmployeeDocuments
{
    public interface IEmployeeDocumentStorageService
    {
        Task SaveUploadedDocumentsAsync(Guid employeeId, Guid? companyId, List<UploadEmployeeDocumentFormItem> incoming, CancellationToken ct);
    }
}