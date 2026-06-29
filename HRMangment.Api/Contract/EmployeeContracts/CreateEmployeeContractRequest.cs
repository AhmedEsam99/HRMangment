using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Contract.EmployeeContracts
{
    public class CreateEmployeeContractRequest
    {
        public Guid EmployeeId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<UploadEmployeeDocumentFormItem> Documents { get; set; } = new();
    }
}