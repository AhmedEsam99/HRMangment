using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Contract.Employee
{
    public class UploadEmployeeDocumentRequest
    {
        public Guid EmployeeId { get; set; }
        public EmployeeDocumentType FileType { get; set; }
        public IFormFile File { get; set; } = default!;
        public string? Notes { get; set; }
        public int SortOrder { get; set; } = 0;
        public string? ExpiringDocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}