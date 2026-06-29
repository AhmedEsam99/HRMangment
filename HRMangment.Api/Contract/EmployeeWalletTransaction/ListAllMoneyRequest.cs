namespace HRMangment.Api.Contract.EmployeeWalletTransaction
{
    public class ListAllMoneyRequest
    {
        public string? Search { get; set; }     // اسم/رقم مدني
        public string? Type { get; set; }       // Credit/Debit
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 8;
    }
}