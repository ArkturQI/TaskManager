using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Project
{
    public class CreateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(200)]
        public string NameProject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer company is required")]
        [MaxLength(200)]
        public string NameCompanyOrder { get; set; } = string.Empty;

        [Required(ErrorMessage = "Executor company is required")]
        [MaxLength(200)]
        public string NameCompanyContract { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        [Range(1, 3, ErrorMessage = "Priority must be between 1 and 3")]
        public ProjectPriority Priority { get; set; }

        [Required(ErrorMessage = "Manager ID is required")]
        public int ManagerId { get; set; }

        public List<int> EmployeeIds { get; set; } = new();
    }
}
