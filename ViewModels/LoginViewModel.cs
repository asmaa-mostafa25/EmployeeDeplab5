using System.ComponentModel.DataAnnotations;

namespace EmployeeDep.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your user name")]
        [Display(Name = "User Name")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
