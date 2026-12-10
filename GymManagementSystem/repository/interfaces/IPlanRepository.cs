using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.interfaces
{
    public interface IPlanRepository
    {
        Task <IEnumerable<Plan>> GetAllAsync (Expression<Func<Plan,bool>>? predicate =null,CancellationToken ct =default);
        Task<Plan?> GetByIdAsync(int id,CancellationToken ct=default);
        Task<int> UpdateAsync (CancellationToken ct=default);
    }
}
