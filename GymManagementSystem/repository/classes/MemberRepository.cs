using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberRepository( GymDbContext dbContext) {
        
               _dbcontext = dbContext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
          _dbcontext.Members.Add(member);

            return await  _dbcontext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct)
        {
            return await _dbcontext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
           return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithMemberShipAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members
                .AsNoTracking()
                .Include(m => m.MemberShips.OrderByDescending(mb => mb.StartDate).Take(1))
                    .ThenInclude(mb => mb.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }


    }
}
