using EmployeeDep.Models;

namespace EmployeeDep.Repositories
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<IEnumerable<Department>> GetAllWithEmployeeCountAsync();

        Task<int> CountAsync();
    }
}
