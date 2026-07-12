using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        [MinLength(5)]
        [MaxLength(100)]
        public string? Email { get; set; }

        public List<Project> Projects { get; set; } = new();
        public List<ProjectTask> AuthoredTasks { get; set; } = new();
        public List<ProjectTask> AssignedTasks { get; set; } = new();
    }
}
