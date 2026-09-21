using Microsoft.AspNetCore.Identity;

namespace EmployeeDep.Models
{
    // Extends the built-in Identity user with a friendly display name,
    // used by Register/Login (Part: Authentication).
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
