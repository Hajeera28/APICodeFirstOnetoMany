using Microsoft.EntityFrameworkCore;

namespace APICodeFAssignment.Models
{
    public class ProjectContext : DbContext
    {
        public ProjectContext() { }

        public ProjectContext(DbContextOptions<ProjectContext> options) : base(options)
        {
        }

        public virtual DbSet<Project> Projects { get; set; }

        public virtual DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>()
                .HasData(new Project()
                {
                    ProjectId = 1,
                    ProjectCode = "PRJ001",
                    ProjectName = "E-Commerce Website",
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = null,
                    Budget = 500000
                },
                  new Project
                  {
                      ProjectId = 2,
                      ProjectCode = "PRJ002",
                      ProjectName = "Mobile Banking App",
                      StartDate = new DateTime(2025, 2, 15),
                      EndDate = null,
                      Budget = 750000
                  },
            new Project
            {
                ProjectId = 3,
                ProjectCode = "PRJ003",
                ProjectName = "AI Chatbot System",
                StartDate = new DateTime(2025, 3, 10),
                EndDate = null,
                Budget = 300000
            });

            modelBuilder.Entity<Employee>()
               .HasData(new Employee()
               {
                   EmployeeId = 1,
                   EmployeeCode = "EMP001",
                   FullName = "John Doe",
                   Email = "john.doe@example.com",
                   Designation = "Software Engineer",
                   Salary = 60000,
                   ProjectId = 1
               },
                 new Employee
                 {
                     EmployeeId = 2,
                     EmployeeCode = "EMP002",
                     FullName = "Jane Smith",
                     Email = "jane.smith@example.com",
                     Designation = "UI/UX Designer",
                     Salary = 55000,
                     ProjectId = 1
                 },
            new Employee
            {
                EmployeeId = 3,
                EmployeeCode = "EMP003",
                FullName = "Michael Brown",
                Email = "michael.brown@example.com",
                Designation = "Project Manager",
                Salary = 80000,
                ProjectId = 2
            });
        }

      
    }
}
