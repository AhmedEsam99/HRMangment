namespace HRMangment.Api.Contract.CashFund
{
    public class CashFundTopUpRequest
    {
        public decimal Amount { get; set; }
        public string Reason { get; set; } = default!;
        public DateTime? TransactionDate { get; set; } // optional
    }
}