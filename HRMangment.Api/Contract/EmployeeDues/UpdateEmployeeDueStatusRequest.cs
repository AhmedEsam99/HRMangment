namespace HRMangment.Api.Contract.EmployeeDues
{
    public class UpdateEmployeeDueStatusRequest
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = default!; // Paid / Rejected / Pending
    }
}