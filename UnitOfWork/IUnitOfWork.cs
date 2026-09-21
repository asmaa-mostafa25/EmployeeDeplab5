using EmployeeDep.Repositories;

namespace EmployeeDep.UnitOfWork
{
    // Coordinates the Employee and Department repositories so that a single
    // SaveChangesAsync() commits every change made through them in one
    // transaction, and exposes only one thing for controllers to depend on.
    public interface IUnitOfWork : IDisposable
    {
        IEmployeeRepository Employees { get; }
        IDepartmentRepository Departments { get; }

        Task<int> SaveChangesAsync();
    }
}
