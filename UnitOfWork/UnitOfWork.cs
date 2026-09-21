using EmployeeDep.Models;
using EmployeeDep.Repositories;

namespace EmployeeDep.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private IEmployeeRepository? _employees;
        private IDepartmentRepository? _departments;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        // Lazily created, and reused for the lifetime of this Unit of Work
        // (itself scoped per-request by DI), so both repositories always share
        // the same DbContext / transaction.
        public IEmployeeRepository Employees => _employees ??= new EmployeeRepository(_context);

        public IDepartmentRepository Departments => _departments ??= new DepartmentRepository(_context);

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
