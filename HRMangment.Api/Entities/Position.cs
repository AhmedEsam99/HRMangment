namespace HRMangment.Api.Entities
{
    public class Position
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public string? Code { get; set; }

        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}