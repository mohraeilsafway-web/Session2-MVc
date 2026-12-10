using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class MemberRepository : GenaricRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberRepository( GymDbContext dbContext)  : base( dbContext )
        {
        
               _dbcontext = dbContext;
        }

        
        public async Task<Member?> GetMemberWithMemberShipAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members
                .AsNoTracking()
                .Include(m => m.MemberShips.OrderByDescending(mb => mb.StartDate).Take(1))
                    .ThenInclude(mb => mb.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking()
                                           .Where(M=>M.Id == id)
                                           .Select(M=>M.Photo)
                                           .FirstOrDefaultAsync(ct);
        }
    }
}
