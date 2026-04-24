using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Models
{
    public class Department
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; } 

        public ICollection<Employee>? Employees { get; set; }
        public ICollection<Meeting>? Meetings { get; set; }
    }
}