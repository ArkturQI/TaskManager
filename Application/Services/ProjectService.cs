using Application.DTO.Employee;
using Application.DTO.Project;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public ProjectService(IProjectRepository projectRepository, IEmployeeRepository employeeRepository)
        {
            _projectRepository = projectRepository;
            _employeeRepository = employeeRepository;
        }

        private static ProjectDto MapToDto(Project p) => new ProjectDto
        {
            Id = p.Id,
            NameProject = p.NameProject,
            NameCompanyOrder = p.NameCompanyOrder,
            NameCompanyContract = p.NameCompanyContract,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            Priority = p.Priority,
            ManagerId = p.ManagerId,
            Manager = p.Manager != null ? new EmployeeDto
            {
                Id = p.Manager.Id,
                FirstName = p.Manager.FirstName,
                MiddleName = p.Manager.MiddleName,
                LastName = p.Manager.LastName,
                Email = p.Manager.Email
            } : null,
            Employees = p.Employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                MiddleName = e.MiddleName,
                LastName = e.LastName,
                Email = e.Email
            }).ToList()
        };

        public async Task<List<ProjectDto>> GetAllAsync()
        {
            var projects = await _projectRepository.GetAllWithEmployeesAndManagerAsync();
            return projects.Select(MapToDto).ToList();
        }

        public async Task<ProjectDto> GetByIdAsync(int id)
        {
            var project = await _projectRepository.GetByIdWithEmployeesAndManagerAsync(id);
            if (project == null)
                throw new KeyNotFoundException($"Project with ID {id} not found");

            return MapToDto(project);
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NameProject))
                throw new ArgumentException("Project name is required");

            if (string.IsNullOrWhiteSpace(dto.NameCompanyOrder))
                throw new ArgumentException("Customer company is required");

            if (string.IsNullOrWhiteSpace(dto.NameCompanyContract))
                throw new ArgumentException("Executor company is required");

            var project = new Project
            {
                NameProject = dto.NameProject,
                NameCompanyOrder = dto.NameCompanyOrder,
                NameCompanyContract = dto.NameCompanyContract,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Priority = dto.Priority,
                ManagerId = dto.ManagerId
            };

            var created = await _projectRepository.CreateAsync(project);

            if (dto.EmployeeIds != null && dto.EmployeeIds.Any())
            {
                await _projectRepository.AddEmployeesAsync(created.Id, dto.EmployeeIds);
            }

            var result = await _projectRepository.GetByIdWithEmployeesAndManagerAsync(created.Id);
            return MapToDto(result!);
        }

        public async Task<ProjectDto> UpdateAsync(int id, UpdateProjectDto dto)
        {
            var existing = await _projectRepository.GetByIdWithEmployeesAndManagerAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Project with ID {id} not found");

            if (string.IsNullOrWhiteSpace(dto.NameProject))
                throw new ArgumentException("Project name is required");

            if (string.IsNullOrWhiteSpace(dto.NameCompanyOrder))
                throw new ArgumentException("Customer company is required");

            if (string.IsNullOrWhiteSpace(dto.NameCompanyContract))
                throw new ArgumentException("Executor company is required");

            existing.NameProject = dto.NameProject;
            existing.NameCompanyOrder = dto.NameCompanyOrder;
            existing.NameCompanyContract = dto.NameCompanyContract;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.Priority = dto.Priority;
            existing.ManagerId = dto.ManagerId;

            await _projectRepository.UpdateAsync(existing);
            return MapToDto(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _projectRepository.GetByIdWithEmployeesAndManagerAsync(id);
            if (project == null)
                throw new KeyNotFoundException($"Project with ID {id} not found");

            await _projectRepository.DeleteAsync(project);
        }

        public async Task<List<ProjectDto>> GetFilteredAsync(
            DateTime? startDateFrom,
            DateTime? startDateTo,
            ProjectPriority? priority,
            string? sortBy,
            bool ascending)
        {
            var projects = await _projectRepository.GetAllWithEmployeesAndManagerAsync();
            var query = projects.AsQueryable();

            if (startDateFrom.HasValue)
                query = query.Where(p => p.StartDate >= startDateFrom.Value);

            if (startDateTo.HasValue)
                query = query.Where(p => p.StartDate <= startDateTo.Value);

            if (priority.HasValue)
                query = query.Where(p => p.Priority == priority.Value);

            query = sortBy?.ToLower() switch
            {
                "name" => ascending
                    ? query.OrderBy(p => p.NameProject)
                    : query.OrderByDescending(p => p.NameProject),
                "startdate" => ascending
                    ? query.OrderBy(p => p.StartDate)
                    : query.OrderByDescending(p => p.StartDate),
                "priority" => ascending
                    ? query.OrderBy(p => p.Priority)
                    : query.OrderByDescending(p => p.Priority),
                _ => query.OrderBy(p => p.Id)
            };

            return query.Select(MapToDto).ToList();
        }

        public async Task<bool> AddEmployeeToProjectAsync(int projectId, int employeeId)
        {
            var project = await _projectRepository.GetByIdWithEmployeesAndManagerAsync(projectId);
            if (project == null)
                throw new KeyNotFoundException($"Project with ID {projectId} not found");

            var employee = await _employeeRepository.GetByIdWithProjectsAsync(employeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");

            if (project.Employees.Any(e => e.Id == employeeId))
                throw new ArgumentException($"Employee {employeeId} is already assigned to project {projectId}");

            project.Employees.Add(employee);
            await _projectRepository.UpdateAsync(project);
            return true;
        }

        public async Task<bool> RemoveEmployeeFromProjectAsync(int projectId, int employeeId)
        {
            var project = await _projectRepository.GetByIdWithEmployeesAndManagerAsync(projectId);
            if (project == null)
                throw new KeyNotFoundException($"Project with ID {projectId} not found");

            var employee = project.Employees.FirstOrDefault(e => e.Id == employeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Employee {employeeId} is not assigned to project {projectId}");

            project.Employees.Remove(employee);
            await _projectRepository.UpdateAsync(project);
            return true;
        }
    }
}