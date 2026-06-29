namespace HRMangment.Api.Contract.CashFund
{
    public class CashFundExpenseRequest
    {
        public Guid? BeneficiaryEmployeeId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = default!;
        public DateTime? TransactionDate { get; set; } // optional
    }
}