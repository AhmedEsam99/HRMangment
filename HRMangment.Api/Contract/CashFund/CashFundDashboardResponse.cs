namespace HRMangment.Api.Contract.CashFund
{
    public class CashFundDashboardResponse
    {
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }
}