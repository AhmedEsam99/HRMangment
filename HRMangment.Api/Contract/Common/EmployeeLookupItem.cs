namespace HRMangment.Api.Contract.Common
{
    public class EmployeeLookupItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? DepartmentName { get; set; }
    }
}