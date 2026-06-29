namespace HRMangment.Api.Entities
{
    public class CashFundTransaction
    {
        public Guid Id { get; set; }

        public Guid CashFundId { get; set; }
        public CashFund? CashFund { get; set; }

        // FundCredit (TopUp) / EmployeeDebit (Expense)
        public string Type { get; set; } = default!;

        public decimal Amount { get; set; }
        public string Reason { get; set; } = default!;
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public decimal BalanceAfter { get; set; }

        // ✅ الموظف المستفيد (يكون null في FundCredit)
        public Guid? BeneficiaryEmployeeId { get; set; }

        public Employee? BeneficiaryEmployee { get; set; }

        // ✅ الأدمن/اليوزر اللي سجل (من JWT)
        public Guid CreatedByUserId { get; set; }
    }
}