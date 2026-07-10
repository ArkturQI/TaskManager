using Application.DTO.Employee;
using Domain.Enums;

namespace Application.DTO.Project
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string NameProject { get; set; } = string.Empty;
        public string NameCompanyOrder { get; set; } = string.Empty;
        public string NameCompanyContract { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ProjectPriority Priority { get; set; }
        public int ManagerId { get; set; }
        public EmployeeDto? Manager { get; set; }
        public List<EmployeeDto> Employees { get; set; } = new();
    }
}
