using Application.Dto.ProjectTask;
using Application.DTO.ProjectTask;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProjectTaskService
    {
        Task<List<ProjectTaskDto>> GetAllAsync();
        Task<ProjectTaskDto> GetByIdAsync(int id);
        Task<List<ProjectTaskDto>> GetByProjectIdAsync(int projectId);
        Task<ProjectTaskDto> CreateAsync(CreateProjectTaskDto dto);
        Task<ProjectTaskDto> UpdateAsync(int id, UpdateProjectTaskDto dto);
        Task DeleteAsync(int id);
        Task<List<ProjectTaskDto>> GetFilteredAsync(
            int? projectId,
            int? assigneeId,
            PriorityTask? status,
            string? sortBy,
            bool ascending);
    }
}
