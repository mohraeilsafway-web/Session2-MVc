using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Accounts
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;

        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "New Password is requied")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Confirm Password is requied")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Confirm password don't match")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
