namespace HRMangment.Api.Contract.EmployeeContracts
{
    public class UploadEmployeeContractRequest
    {
        public int EmployeeId { get; set; }
        public IFormFile File { get; set; } = default!;
    }
}