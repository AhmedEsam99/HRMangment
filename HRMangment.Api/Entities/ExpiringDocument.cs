using System.Text.Json.Serialization;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Entities
{
    public class ExpiringDocument
    {
        public Guid Id { get; set; }

        public string DocumentType { get; set; } = default!;
        public string? DocumentNumber { get; set; }

        public DateTime? IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public DocumentStatus Status { get; set; } = DocumentStatus.Valid;

        public DocumentPriority Priority { get; set; } = DocumentPriority.Normal;

        public string? Notes { get; set; }
        public string? FilePath { get; set; }

        public Guid? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public Guid? CompanyId { get; set; }
        public Company? Company { get; set; }

        [JsonIgnore]
        public string PriorityColor => Priority switch
        {
            DocumentPriority.Urgent => "#FF3B30",
            DocumentPriority.Low => "#FF9500",
            _ => "#34C759"
        };
    }
}