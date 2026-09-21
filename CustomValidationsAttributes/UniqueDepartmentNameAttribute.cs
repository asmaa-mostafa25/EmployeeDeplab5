using EmployeeDep.Models;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDep.CustomValidationsAttributes
{
    public class UniqueDepartmentNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // AppDbContext no longer has a parameterless constructor (it now
            // gets its connection via Dependency Injection - see Program.cs),
            // so we resolve it from the current request's service container
            // instead of `new AppDbContext()`. ASP.NET Core's model validation
            // pipeline wires ValidationContext.GetService() up to the request's
            // IServiceProvider automatically.
            var context = (AppDbContext?)validationContext.GetService(typeof(AppDbContext));

            if (context == null)
            {
                // Should never happen once AppDbContext is registered in DI,
                // but fail safely instead of throwing a NullReferenceException.
                return ValidationResult.Success;
            }

            string? name = value?.ToString();

            bool exists = context.Departments.Any(x => x.Name == name);

            if (exists)
            {
                return new ValidationResult("Department name already exists");
            }

            return ValidationResult.Success;
        }
    }
}
