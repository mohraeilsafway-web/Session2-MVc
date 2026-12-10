using GymManagementSystem.Entities;

namespace GymManagementSystem.repository.interfaces
{
    public interface ITrainerRepository :IGenaricRepository<Trainer>
    {
        Task<Trainer> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
    }
}
