using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Entities
{
    public class EmployeeDocument
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = default!;

        public Guid? CompanyId { get; set; }
        public Company? Company { get; set; }

        public EmployeeDocumentType FileType { get; set; }

        public string FilePath { get; set; } = default!;

        // ✅ Metadata
        public string? OriginalFileName { get; set; }

        public string? ContentType { get; set; }
        public long? SizeBytes { get; set; }

        public string? Notes { get; set; }

        // لو عايز ترتيب للعرض
        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}