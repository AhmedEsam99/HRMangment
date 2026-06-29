namespace HRMangment.Api.Entities
{
    public class EmployeeDue
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public decimal Amount { get; set; }
        public string? Description { get; set; }

        public DateTime DueDate { get; set; } = DateTime.UtcNow;

        // Pending / Paid / Rejected
        public string Status { get; set; } = "Pending";

        // Admin/User from token (Identity غالبًا string)
        public string CreatedByUserId { get; set; } = default!;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}