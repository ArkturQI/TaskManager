using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IProjectTaskRepository
    {
        Task<List<ProjectTask>> GetAllWithRelationsAsync();
        Task<ProjectTask?> GetByIdWithRelationsAsync(int id);
        Task<List<ProjectTask>> GetProjectInfoByIdAsync (int projectId);
        Task<List<ProjectTask>> GetProjectByAssigneeAsync(int assingneeId);
        Task<ProjectTask> CreateTaskAsync(ProjectTask create);

        Task UpdateTaskAsync(ProjectTask update);
        Task DeleteTaskAsync(ProjectTask delete);
    }
}
