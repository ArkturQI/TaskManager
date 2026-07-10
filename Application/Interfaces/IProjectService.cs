using Application.DTO.Project;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IProjectService
    {
        Task<List<ProjectDto>> GetAllAsync();
        Task<ProjectDto> GetByIdAsync(int id);
        Task<ProjectDto> CreateAsync(CreateProjectDto dto);
        Task<ProjectDto> UpdateAsync(int id, UpdateProjectDto dto);
        Task DeleteAsync(int id);

        // filter and sort
        Task<List<ProjectDto>> GetFilteredAsync(DateTime? startDateFrom, DateTime? startDateTo,
            ProjectPriority? priority, string? sortBy, bool ascending);

        // add/delete employees
        Task<bool> AddEmployeeToProjectAsync(int projectId, int employeeId);
        Task<bool> RemoveEmployeeFromProjectAsync(int projectId, int employeeId);
    }
}
