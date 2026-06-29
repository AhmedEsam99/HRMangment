namespace HRMangment.Api.Contract.Employee
{
    public class DashboardCountsResponse
    {
        public int EmployeesCount { get; set; }
        public int UrgentDocumentsCount { get; set; }
        public int LowDocumentsCount { get; set; }
    }
}