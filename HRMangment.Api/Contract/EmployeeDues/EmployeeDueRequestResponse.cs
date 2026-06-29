using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Contract.EmployeeDues
{
    public class EmployeeDueRequestResponse
    {
        public Guid Id { get; set; }
        public EmployeeBriefResponse Employee { get; set; } = new();
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = default!;
        public DateTime CreatedAtUtc { get; set; }
    }
}