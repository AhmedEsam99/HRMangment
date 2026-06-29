namespace HRMangment.Api.Contract.Employee
{
    public class EmployeeDocumentResponse
    {
        public Guid Id { get; set; }
        public string DocumentType { get; set; } = default!;
        public string? FilePath { get; set; }

        public string? OriginalFileName { get; set; }
        public string? ContentType { get; set; }
        public long? SizeBytes { get; set; }

        public string? Notes { get; set; }
        public int SortOrder { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}