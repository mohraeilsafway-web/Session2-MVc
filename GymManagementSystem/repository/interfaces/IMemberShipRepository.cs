using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.interfaces
{
    public interface IMemberShipRepository :IGenaricRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMemberShipWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default);

    }
}
