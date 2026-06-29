using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Contract.EmployeeWarnings
{
    public class CreateEmployeeWarningRequest
    {
        public Guid EmployeeId { get; set; }
        public string Reason { get; set; } = default!;
        public string ActionTaken { get; set; } = default!;
        public decimal? DeductionAmount { get; set; }

        // optional attachments
        public List<UploadEmployeeDocumentFormItem>? Documents { get; set; }
    }
}