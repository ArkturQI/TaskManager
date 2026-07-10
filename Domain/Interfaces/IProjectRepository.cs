using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllWithEmployeesAndManagerAsync();
        Task<Project?> GetByIdWithEmployeesAndManagerAsync(int id);
        Task<Project> CreateAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);
        Task AddEmployeesAsync(int projectId, List<int> employeeIds);
    }
}
