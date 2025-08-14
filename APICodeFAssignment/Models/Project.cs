using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace APICodeFAssignment.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required, StringLength(10)]
        public string ProjectCode { get; set; } = null!;

        [Required, StringLength(100)]
        public string ProjectName { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required, Precision(18, 2)]
        public decimal Budget { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
