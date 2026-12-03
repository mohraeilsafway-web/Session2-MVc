using AutoMapper;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.MemberShip;

namespace GymManagementSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepo;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShipRepository memberShipRepo,IMapper mapper)
        {
            _memberShipRepo = memberShipRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memperships = await _memberShipRepo.GetAllMemberShipWithMembersAndPlansAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memperships);
        }
    }
}
