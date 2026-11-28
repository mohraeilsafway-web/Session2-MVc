using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate ,CancellationToken ct);
    }
}
