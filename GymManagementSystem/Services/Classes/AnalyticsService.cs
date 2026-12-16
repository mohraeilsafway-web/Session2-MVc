
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenaricRepository<Member> _memberRepo;
        private readonly IGenaricRepository<Trainer> _trainerRepo;
        private readonly IGenaricRepository<Session> _sessionRepo;
        private readonly IPlanRepository _planRepo;

        public AnalyticsService(IGenaricRepository<Member> memberRepo,
                                IGenaricRepository<Trainer> trainerRepo,
                                    IGenaricRepository<Session> sessionRepo,
                                    IPlanRepository planRepo)
        {
           _memberRepo = memberRepo;
           _trainerRepo = trainerRepo;
           _sessionRepo = sessionRepo;
           _planRepo = planRepo;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _memberRepo.CountAsync(
                M => M.MemberShips.Any(Mb => Mb.StartDate < DateTime.Now && Mb.EndDate > DateTime.Now),
                ct),
                ActivePlans = (await _planRepo.GetAllAsync(P => P.IsActive, ct)).Count(),
                TotalTrainers = await _trainerRepo.CountAsync(ct: ct),
                UpcomingSessions = await _sessionRepo.CountAsync(S => S.StartDate > DateTime.Now, ct),
                OngoingSessions = await _sessionRepo.CountAsync(S => S.StartDate < DateTime.Now && S.EndDate > DateTime.Now, ct),
                CompletedSessions = await _sessionRepo.CountAsync(S => S.EndDate < DateTime.Now, ct)
            };
        }
    }
}
