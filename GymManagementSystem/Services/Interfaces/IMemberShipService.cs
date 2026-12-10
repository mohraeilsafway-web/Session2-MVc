using GymManagementSystem.ViewModels.MemberShip;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int Id, CancellationToken ct = default);

    }
}
