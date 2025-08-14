using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace APICodeFAssignment.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required, StringLength(8)]
        public string EmployeeCode { get; set; } = null!;

        [Required, StringLength(150)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, StringLength(50)]
        public string Designation { get; set; } = null!;

        [Required, Precision(18, 2)]
        public decimal Salary { get; set; }

        [Required]
        public int ProjectId { get; set; }

        public Project Project { get; set; } = null!;
    }
}
