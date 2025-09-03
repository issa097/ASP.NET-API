using System.ComponentModel.DataAnnotations;

namespace ConsumeApiProject.Models
{
    public class Employees
    {
     [Key]
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePosition { get; set; }
    }
}
