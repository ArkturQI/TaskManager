using Application.DTO.Employee;
using Domain.Enums;

namespace Application.Dto.ProjectTask
{
    public class ProjectTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public int Priority { get; set; }
        public PriorityTask Status { get; set; } = PriorityTask.Start;
        public int ProjectId { get; set; }
        public EmployeeDto? Author { get; set; }
        public EmployeeDto? Assignee { get; set; }
    }
}
