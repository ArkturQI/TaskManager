using Domain.Enums;

namespace Domain.Entities
{
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;          
        public string? Description { get; set; } = string.Empty;   
        public int Priority { get; set; }
        public PriorityTask Status { get; set; } = PriorityTask.Start;

        // relations
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int AuthorId { get; set; }
        public Employee? Author { get; set; }

        public int? AssigneeId { get; set; }   
        public Employee? Assignee { get; set; }
    }
}