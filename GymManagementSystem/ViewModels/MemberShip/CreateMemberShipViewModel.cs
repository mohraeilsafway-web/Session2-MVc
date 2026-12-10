using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberShip
{
    public class CreateMemberShipViewModel
    {
        [Display(Name = "Member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Member")]
        public int MemberId { get; set; }

        [Display(Name = "Plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Plan")]
        public int PlanId { get; set; }

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

    }
}
