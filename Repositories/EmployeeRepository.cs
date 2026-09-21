using EmployeeDep.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDep.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<Employee> Employees, int TotalCount)> SearchAsync(
            string? search, int page, int pageSize)
        {
            var query = _dbSet.Include(e => e.Department).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.ToLower().Contains(search.ToLower()));
            }

            int totalCount = await query.CountAsync();

            var employees = await query
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (employees, totalCount);
        }

        public async Task<IEnumerable<Employee>> GetByDepartmentIdAsync(int departmentId)
        {
            return await _dbSet
                .Include(e => e.Department)
                .Where(e => e.DepartmentId == departmentId)
                .ToListAsync();
        }

        public async Task<bool> ExistsInDepartmentAsync(string name, int departmentId, int? excludeId = null)
        {
            return await _dbSet.AnyAsync(e =>
                e.Name.ToLower() == name.ToLower() &&
                e.DepartmentId == departmentId &&
                (!excludeId.HasValue || e.Id != excludeId.Value));
        }

        public Task<int> CountAsync() => _dbSet.CountAsync();

        public Task<decimal> AverageSalaryAsync() => _dbSet.AverageAsync(e => e.Salary);

        public Task<decimal> MaxSalaryAsync() => _dbSet.MaxAsync(e => e.Salary);

        public Task<decimal> MinSalaryAsync() => _dbSet.MinAsync(e => e.Salary);
    }
}
