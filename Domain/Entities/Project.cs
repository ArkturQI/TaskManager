using Domain.Enums;

namespace Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string NameProject { get; set; } = string.Empty;
        public string NameCompanyOrder { get; set; } = string.Empty;

        public string NameCompanyContract { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public ProjectPriority Priority { get; set; }

        public int ManagerId { get; set; }
        public Employee? Manager { get; set; }

        public List<Employee> Employees { get; set; } = new();
        public List<ProjectTask> Tasks { get; set; } = new();
    }
}
