using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class GenaricRepository<T> : IGenaricRepository<T> where T : BaseEntity
    {
        private readonly GymDbContext _dbContext;

        public GenaricRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _dbContext.Set<T>().Add(entity);

            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.Set<T>().AnyAsync(predicate, ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
            if (predicate is not null)
                return await _dbContext.Set<T>().CountAsync(predicate, ct);

            return await _dbContext.Set<T>().CountAsync(ct);

        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbContext.Set<T>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking, CancellationToken ct)
        {

            return await (tracking ? _dbContext.Set<T>().FirstOrDefaultAsync(predicate, ct) : _dbContext.Set<T>().AsNoTracking().FirstOrDefaultAsync(predicate, ct));

        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<T>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
         
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
