using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.ProjectTask
{
    public class CreateProjectTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Priority { get; set; }
        public PriorityTask Status { get; set; } = PriorityTask.Start;
        public int ProjectId { get; set; }
        public int AuthorId { get; set; }
        public int AssigneeId { get; set; }
    }
}
