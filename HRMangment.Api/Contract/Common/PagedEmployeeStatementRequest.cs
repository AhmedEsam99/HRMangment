namespace HRMangment.Api.Contract.Common
{
    public class PagedEmployeeStatementRequest
    {
        public Guid EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}