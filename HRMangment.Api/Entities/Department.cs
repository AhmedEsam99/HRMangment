using System.ComponentModel.DataAnnotations;

namespace HRMangment.Api.Entities
{
    public class Department
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public string? Code { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Position> Positions { get; set; } = new List<Position>();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}