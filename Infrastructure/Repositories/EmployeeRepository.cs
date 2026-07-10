using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly TaskManagerDbContext _context;

        public EmployeeRepository(TaskManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllWithProjectsAsync()
        {
            return await _context.Employees
                .Include(e => e.Projects)
                .ToListAsync();
        }

        public async Task<Employee?> GetByIdWithProjectsAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Projects)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }
}