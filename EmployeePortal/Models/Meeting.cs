using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePortal.Models
{
    public class Meeting
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        //[Required]
        //public DateTime ScheduledTime { get; set; }
        public DateTime ScheduledTime { get; set; }
        [Required]
        public int DepartmentId { get; set; }

     
        public Department? Department { get; set; }
    }
}