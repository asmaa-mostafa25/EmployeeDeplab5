using System.Linq.Expressions;

namespace EmployeeDep.Repositories
{
    // A generic contract for basic CRUD operations, shared by every entity's
    // repository. Controllers/services depend on this abstraction (Dependency
    // Inversion Principle) instead of talking to EF Core / AppDbContext directly.
    //
    // It stays deliberately small (Interface Segregation Principle): entities that
    // need extra, specific queries get their own repository interface
    // (IEmployeeRepository, IDepartmentRepository) that extends this one, instead
    // of bloating this generic contract with entity-specific methods.
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
    }
}
