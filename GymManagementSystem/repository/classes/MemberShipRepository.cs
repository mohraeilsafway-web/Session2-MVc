using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class MemberShipRepository : GenaricRepository<MemberShip> , IMemberShipRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberShipRepository (GymDbContext dbcontext) : base (dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbcontext.MemberShips.AsNoTracking()
                                             .Include(M => M.Member)
                                             .Include(M => M.Plan);

            if(predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(M=>M.StartDate).ToListAsync(ct);

        }

        

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId,DateTime dateTime ,CancellationToken ct = default)
        {
            return await _dbcontext.MemberShips.AsNoTracking()
                                         .Where(M => M.MemberId == memberId && M.EndDate > dateTime)
                                         .Select(M => M.EndDate)
                                         .MaxAsync(endDate => (DateTime?)endDate, ct);
        }
    }
}
