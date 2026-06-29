namespace HRMangment.Api.Contract.EmployeeWalletTransaction
{
    public class WalletSummaryResponse
    {
        public Guid EmployeeId { get; set; }
        public decimal CurrentBalance { get; set; }
    }
}