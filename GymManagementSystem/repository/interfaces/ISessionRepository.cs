using GymManagementSystem.Entities;

namespace GymManagementSystem.repository.interfaces
{
    public interface ISessionRepository: IGenaricRepository<Session>
    {
        Task<Session> GetSessionDetailsAsync(int id, CancellationToken ct = default);
    }
}
