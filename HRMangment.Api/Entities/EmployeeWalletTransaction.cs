namespace HRMangment.Api.Entities
{
    public class EmployeeWalletTransaction
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        public string Type { get; set; } = default!; // Credit / Debit
        public decimal Amount { get; set; }

        public decimal BalanceAfter { get; set; }

        public string? Reason { get; set; }
        public string? ReferenceType { get; set; }
        public string? ReferenceId { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public Employee? Employee { get; set; }
    }
}