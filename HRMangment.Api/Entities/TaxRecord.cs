namespace HRMangment.Api.Entities
{
    public class TaxRecord
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; } = default!;

        public string TaxNumber { get; set; } = default!;

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public string Status { get; set; } = "Active";

        public string? FilePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}