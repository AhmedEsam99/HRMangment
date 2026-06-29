namespace HRMangment.Api.Contract.CashFund
{
    public class CashFundTransactionResponse
    {
        public Guid Id { get; set; }
        public Guid CashFundId { get; set; }

        public string Type { get; set; } = default!;
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Reason { get; set; } = default!;
        public DateTime TransactionDate { get; set; }

        public Guid? BeneficiaryEmployeeId { get; set; }

        // ✅ ده اللي جاي من التوكن
        public Guid CreatedByUserId { get; set; }

        public decimal FundCurrentBalance { get; set; }
        public decimal FundTotalIn { get; set; }
        public decimal FundTotalOut { get; set; }
    }
}