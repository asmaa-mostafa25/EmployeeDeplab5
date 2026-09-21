using EmployeeDep.Models;

namespace EmployeeDep.Repositories
{
    // Employee-specific queries that don't belong in the generic repository
    // (paged/filtered search with the Department already included, duplicate-name
    // checks, etc.).
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<(IEnumerable<Employee> Employees, int TotalCount)> SearchAsync(
            string? search, int page, int pageSize);

        Task<IEnumerable<Employee>> GetByDepartmentIdAsync(int departmentId);

        Task<bool> ExistsInDepartmentAsync(string name, int departmentId, int? excludeId = null);

        Task<int> CountAsync();

        Task<decimal> AverageSalaryAsync();
        Task<decimal> MaxSalaryAsync();
        Task<decimal> MinSalaryAsync();
    }
}
