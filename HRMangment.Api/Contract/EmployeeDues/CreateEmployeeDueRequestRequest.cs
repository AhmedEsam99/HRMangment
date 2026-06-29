namespace HRMangment.Api.Contract.EmployeeDues
{
    public class CreateEmployeeDueRequestRequest
    {
        public Guid EmployeeId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
    }
}