using GymManagementSystem.Entities;

namespace GymManagementSystem.repository.interfaces
{
    public interface IPlanRepository
    {
        Task <IEnumerable<Plan>> GetAllAsync (CancellationToken ct =default);
        Task<Plan?> GetByIdAsync(int id,CancellationToken ct=default);
        Task<int> UpdateAsync (CancellationToken ct=default);
    }
}
