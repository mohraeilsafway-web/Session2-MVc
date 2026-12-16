using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Accounts
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = default!;
    }
}
