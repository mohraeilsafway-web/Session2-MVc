using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.interfaces
{
    public interface IMemberRepository :IGenaricRepository<Member>
    {
        Task<Member> GetMemberWithMemberShipAsync(int id,   CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);
        


    }
}
    

