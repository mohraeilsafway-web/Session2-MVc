using GymManagementSystem.ViewModels.MemberShip;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);

    }
}
