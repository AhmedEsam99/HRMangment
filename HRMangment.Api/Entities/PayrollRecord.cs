namespace HRMangment.Api.Entities
{
    public class PayrollRecord
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = default!;

        public int Year { get; set; }
        public int Month { get; set; }

        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }

        public decimal NetSalary => BasicSalary + Allowances - Deductions;

        public bool IsPaid { get; set; } = false;
        public DateTime? PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}