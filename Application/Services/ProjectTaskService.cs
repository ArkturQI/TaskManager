using Application.Dto.ProjectTask;
using Application.DTO.Employee;
using Application.DTO.ProjectTask;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services
{
    public class ProjectTaskService : IProjectTaskService
    {

        private readonly IProjectTaskRepository _taskRepository;

        public ProjectTaskService(IProjectTaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        private static ProjectTaskDto MapToDto(ProjectTask t) => new ProjectTaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Priority = t.Priority,
            Status = t.Status,
            ProjectId = t.ProjectId,
            Author = t.Author != null ? new EmployeeDto
            {
                Id = t.Author.Id,
                FirstName = t.Author.FirstName,
                MiddleName = t.Author.MiddleName,
                LastName = t.Author.LastName,
                Email = t.Author.Email
            } : null,
            Assignee = t.Assignee != null ? new EmployeeDto
            {
                Id = t.Assignee.Id,
                FirstName = t.Assignee.FirstName,
                MiddleName = t.Assignee.MiddleName,
                LastName = t.Assignee.LastName,
                Email = t.Assignee.Email
            } : null
        };

        public async Task<ProjectTaskDto> CreateAsync(CreateProjectTaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required");

            var task = new ProjectTask
            {
                Title = dto.Title,
                Description = dto.Description = string.Empty,
                Priority = dto.Priority,
                Status = dto.Status,
                ProjectId = dto.ProjectId,
                AuthorId = dto.AuthorId,
                AssigneeId = dto.AssigneeId
            };

            var created = await _taskRepository.CreateTaskAsync(task);
            var result = await _taskRepository.GetByIdWithRelationsAsync(created.Id);
            return MapToDto(result!);
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdWithRelationsAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");
            await _taskRepository.DeleteTaskAsync(task);
        }

        public async Task<List<ProjectTaskDto>> GetAllAsync()
        {
            var tasks = await _taskRepository.GetAllWithRelationsAsync();
            return tasks.Select(MapToDto).ToList();
        }

        public async Task<ProjectTaskDto> GetByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdWithRelationsAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");
            return MapToDto(task);
        }

        public async Task<List<ProjectTaskDto>> GetByProjectIdAsync(int projectId)
        {
            var tasks = await _taskRepository.GetProjectInfoByIdAsync(projectId);
            return tasks.Select(MapToDto).ToList();
        }

        public async Task<List<ProjectTaskDto>> GetFilteredAsync(int? projectId, int? assigneeId, PriorityTask? status, string? sortBy, bool ascending)
        {
            var tasks = await _taskRepository.GetAllWithRelationsAsync();
            var query = tasks.AsQueryable();

            if (projectId.HasValue)
                query = query.Where(t => t.ProjectId == projectId.Value);
            if (assigneeId.HasValue)
                query = query.Where(t => t.AssigneeId == assigneeId.Value);
            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            query = sortBy?.ToLower() switch
            {
                "title" => ascending ? query.OrderBy(t => t.Description) : query.OrderByDescending(t => t.Title),
                "priority" => ascending ? query.OrderBy(t => t.Priority) : query.OrderByDescending(t => t.Priority),
                "status" => ascending ? query.OrderBy(t => t.Status) : query.OrderByDescending(t => t.Status),
                _ => query.OrderBy(t => t.Id)
            };

            return query.Select(MapToDto).ToList();
        }

        public async Task<ProjectTaskDto> UpdateAsync(int id, UpdateProjectTaskDto dto)
        {
            var existing = await _taskRepository.GetByIdWithRelationsAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required");

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Priority = dto.Priority;
            existing.Status = dto.Status;
            existing.AssigneeId = dto.AssigneeId;

            await _taskRepository.UpdateTaskAsync(existing);
            return MapToDto(existing);
        }
    }
}
