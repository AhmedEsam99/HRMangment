namespace HRMangment.Api.Contract.Common
{
    public class EmployeeSummaryRequest
    {
        public Guid EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}