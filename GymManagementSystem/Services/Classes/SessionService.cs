using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.MemberShip;
using GymManagementSystem.ViewModels.Sessions;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepo;

        public SessionService(ISessionRepository sessionRepo,
                                 IMapper mapper,
                                 ITrainerRepository trainerRepo)
        {
            _sessionRepo = sessionRepo;
            _mapper = mapper;
            _trainerRepo = trainerRepo;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var isTrainerExists = await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!isTrainerExists)
                return false;

            if (model.Capacity < 1 || model.Capacity > 25)
                return false;

            var now = DateTime.Now;
            if (model.StartDate <= now)
                return false;

            if (model.EndDate <= model.StartDate)
                return false;

            var session = _mapper.Map<Session>(model);
            session.CreatedAt = now;

            return await _sessionRepo.AddAsync(session, ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
                return false;

            var now = DateTime.Now;

            
            bool isOngoing = now >= session.StartDate && now <= session.EndDate;
            if (isOngoing)
                return false;

            var result = await _sessionRepo.DeleteAsync(session, ct);
            return result > 0;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionDetailsAsync(id, ct);
            if (session is null)
                return null;
            return _mapper.Map<Session, SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(s => s.Id == id, false, ct);

            if (session is null)
                return null;



            if (session.StartDate <= DateTime.Now)
            {
                throw new InvalidOperationException("Only upcoming sessions can be edited.");

            }


            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
                return false;

            var now = DateTime.Now;
            if (session.StartDate <= now)
                return false;

            var isTrainerExists = await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!isTrainerExists)
                return false;

            if (model.StartDate <= now || model.EndDate <= model.StartDate)
                return false;

            var isOverlapping = await _sessionRepo.AnyAsync(s =>
                s.Id != id &&
                s.TrainerId == model.TrainerId &&
                s.StartDate < model.EndDate &&
                s.EndDate > model.StartDate, ct);

            if (isOverlapping)
                return false;


            bool isSameData =
                session.Description == model.Description &&
                session.StartDate == model.StartDate &&
                session.EndDate == model.EndDate &&
                session.TrainerId == model.TrainerId;
                

            if (isSameData)
                return true;

            _mapper.Map(model, session);

            var result = await _sessionRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
