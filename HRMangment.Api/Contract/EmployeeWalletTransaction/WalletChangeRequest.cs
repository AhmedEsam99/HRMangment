namespace HRMangment.Api.Contract.EmployeeWalletTransaction
{
    public class WalletChangeRequest
    {
        public Guid EmployeeId { get; set; }
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
        public string? ReferenceType { get; set; }
        public string? ReferenceId { get; set; }
    }
}