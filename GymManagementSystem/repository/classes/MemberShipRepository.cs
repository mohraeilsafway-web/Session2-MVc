using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberShipRepository (GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _dbcontext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
