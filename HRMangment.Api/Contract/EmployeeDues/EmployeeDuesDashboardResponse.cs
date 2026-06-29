namespace HRMangment.Api.Contract.EmployeeDues
{
    public class EmployeeDuesDashboardResponse
    {
        public decimal TotalOutstandingAmount { get; set; } // إجمالي المستحقات (Pending)
        public int PendingCount { get; set; }              // طلبات معلقة
        public int ProcessedThisMonthCount { get; set; }   // Paid/Rejected هذا الشهر
    }
}