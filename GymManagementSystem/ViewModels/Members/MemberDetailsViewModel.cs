namespace GymManagementSystem.ViewModels.Members
{
    public class MemberDetailsViewModel :MemberViewModel
    {
        public string Address { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public string MemberShipStatus { get; set; } = default!;
        public string MemberShipStartDate { get; set; } = default!;
        public string MemberShipEndDate { get; set; } = default!;


    }
}
