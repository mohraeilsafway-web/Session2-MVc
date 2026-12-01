using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member> GetMemberWithMemberShipAsync (int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
    }
}
    

