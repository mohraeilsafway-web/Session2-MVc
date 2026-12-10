using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class SessionsRepository : GenaricRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbcontext;
        public SessionsRepository(GymDbContext dbcontext) : base(dbcontext) 
        {
            _dbcontext = dbcontext;
        }

        public async Task<Session> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AsNoTracking()
                                            .Include(S => S.Trainer)
                                            .FirstOrDefaultAsync(S => S.Id == id, ct);


        }
    }
}
