namespace HRMangment.Api.Contract.Common
{
    public class PagedQueryRequest
    {
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 8;
    }
}