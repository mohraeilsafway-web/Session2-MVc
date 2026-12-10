using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.MemberShip;
using GymManagementSystem.ViewModels.Sessions;

namespace GymManagementSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepo;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepository _planRepo;

        public MemberShipService(IMemberShipRepository memberShipRepo,IMapper mapper,
                                             IMemberRepository memberRepo,IPlanRepository planRepo)
        {
            _memberShipRepo = memberShipRepo;
            _mapper = mapper;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
        }

        public async Task<bool> CancelMembershipAsync(int Id, CancellationToken ct = default)
        {
            var membership = await _memberShipRepo.FirstOrDefaultAsync(M =>M .Id == Id && M.EndDate > DateTime.Now, true, ct);

            if (membership is null)
                return false;

            if (membership.StartDate > DateTime.Now)
            {
                return await _memberShipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatetAt = DateTime.Now;
                return await _memberShipRepo.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)

        {

            var isMemberExists = await _memberRepo.AnyAsync(M => M.Id == model.MemberId, ct);

            if (!isMemberExists)

                return false;



            var plan = await _planRepo.GetByIdAsync(model.PlanId, ct);

            if (plan is null || !plan.IsActive)

                return false;



            var startdate = model.StartDate ?? DateTime.Now;

            if (startdate < DateTime.Now.Date)

                return false;



            var latestEndDate = await _memberShipRepo.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);

            if (latestEndDate.HasValue && startdate < latestEndDate.Value)

                startdate = latestEndDate.Value;



            var membership = new MemberShip()

            {

                MemberId = model.MemberId,

                PlanId = model.PlanId,

                StartDate = startdate,

                CreatedAt = DateTime.Now,

                EndDate = startdate.AddDays(plan.DurationDays)

            };

            return await _memberShipRepo.AddAsync(membership, ct) > 0;


        }
        

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memperships = await _memberShipRepo.GetAllMemberShipWithMembersAndPlansAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memperships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
