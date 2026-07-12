using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TaskRepository : IProjectTaskRepository
    {
        private readonly TaskManagerDbContext _context;

        public TaskRepository(TaskManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectTask>> GetAllWithRelationsAsync()
        {
            return await _context.Set<ProjectTask>()
                .Include(t => t.Author)
                .Include(t => t.Assignee)
                .Include(t => t.Project)
                .ToListAsync();
        }

        public async Task<ProjectTask?> GetByIdWithRelationsAsync(int id)
        {
            return await _context.Set<ProjectTask>()
                .Include(t => t.Author)
                .Include(t => t.Assignee)
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<ProjectTask>> GetProjectInfoByIdAsync(int projectId)
        {
            return await _context.Set<ProjectTask>()
               .Include(t => t.Author)
               .Include(t => t.Assignee)
               .Where(t => t.ProjectId == projectId)
               .ToListAsync();
        }

        public async Task<List<ProjectTask>> GetProjectByAssigneeAsync(int assingneeId)
        {
            return await _context.Set<ProjectTask>()
                .Include(t => t.Author)
                .Include(t => t.Assignee)
                .Where(t => t.AssigneeId == assingneeId)
                .ToListAsync();
        }

        public async Task<ProjectTask> CreateTaskAsync(ProjectTask create)
        {
            _context.Set<ProjectTask>().Add(create);
            await _context.SaveChangesAsync();
            return create;
        }

        public async Task UpdateTaskAsync(ProjectTask update)
        {
            _context.Set<ProjectTask>().Update(update);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(ProjectTask delete)
        {
            _context.Set<ProjectTask>().Remove(delete);
            await _context.SaveChangesAsync();
        }
    }
}