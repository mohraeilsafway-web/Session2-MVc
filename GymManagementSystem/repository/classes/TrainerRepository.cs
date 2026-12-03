using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.repository.classes
{
    public class TrainerRepository : GenaricRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {

            _dbcontext = dbContext;
        }

        public async Task<Trainer> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.AsNoTracking()
                                 .Include(T => T.Sessions)
                                   .FirstOrDefaultAsync(T => T.Id == id, ct);
        }
    }
}
