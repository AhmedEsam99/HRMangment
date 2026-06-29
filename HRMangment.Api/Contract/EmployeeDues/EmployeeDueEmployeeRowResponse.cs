using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Contract.EmployeeDues
{
    public class EmployeeDueEmployeeRowResponse
    {
        public EmployeeBriefResponse Employee { get; set; } = new();
        public decimal TotalDueAmount { get; set; } // إجمالي المستحق (حسب الفلتر)
        public string Status { get; set; } = "Pending";
        public DateTime LastDueDate { get; set; }
    }
}