using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly TaskManagerDbContext _context;

        public ProjectRepository(TaskManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllWithEmployeesAndManagerAsync()
        {
            return await _context.Projects
                .Include(p => p.Manager)
                .Include(p => p.Employees)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdWithEmployeesAndManagerAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Manager)
                .Include(p => p.Employees)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Project> CreateAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Project project)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        public async Task AddEmployeesAsync(int projectId, List<int> employeeIds)
        {
            var project = await _context.Projects
                .Include(p => p.Employees)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) return;

            var employees = await _context.Employees
                .Where(e => employeeIds.Contains(e.Id))
                .ToListAsync();

            foreach (var employee in employees)
            {
                if (!project.Employees.Contains(employee))
                {
                    project.Employees.Add(employee);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}