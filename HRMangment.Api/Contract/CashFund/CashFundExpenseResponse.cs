namespace HRMangment.Api.Contract.CashFund
{
    public class CashFundExpenseResponse
    {
        public Guid TransactionId { get; set; }
        public decimal BalanceAfter { get; set; }

        public decimal FundCurrentBalance { get; set; }
        public decimal FundTotalIn { get; set; }
        public decimal FundTotalOut { get; set; }
    }
}