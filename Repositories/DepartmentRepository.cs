using EmployeeDep.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDep.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Department>> GetAllWithEmployeeCountAsync()
        {
            return await _dbSet
                .Include(d => d.Employees)
                .ToListAsync();
        }

        public Task<int> CountAsync() => _dbSet.CountAsync();
    }
}
