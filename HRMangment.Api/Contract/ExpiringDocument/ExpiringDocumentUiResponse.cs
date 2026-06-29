namespace HRMangment.Api.Contract.ExpiringDocument
{
    public class ExpiringDocumentUiResponse
    {
        public Guid Id { get; set; }
        public string DocumentType { get; set; } = default!;
        public string? DocumentNumber { get; set; }

        public DateTime? IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public string Status { get; set; } = default!;
        public string Priority { get; set; } = default!;
        public string PriorityColor { get; set; } = default!;

        public string? Notes { get; set; }
        public string? FilePath { get; set; }

        public Guid? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public EmployeeBriefResponse? Employee { get; set; }
    }
}