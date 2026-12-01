using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMapper _mapper;

        public MemberService( IMemberRepository memberRepo,
                                  IMapper mapper) { 
        
        _memberRepo = memberRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;
            var isPhoneExists =await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
             if(isPhoneExists)
                return false;
            var isEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExists)
                return false;
            var member = _mapper.Map<Member>(model);
            var result = await _memberRepo.AddAsync(member, ct);
            return result > 0;


        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            //return members.Select(M => new MemberViewModel()
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Phone = M.Phone,
            //    Email = M.Email,
            //    Gender = M.Gender.ToString()
            //});

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member= await _memberRepo.GetMemberWithMemberShipAsync(id, ct);
            if (member is null )
                return null;
            return _mapper.Map<Member, MemberDetailsViewModel>(member);

            //return new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Phone = member.Phone,
            //    Email = member.Email,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString(),
            //    Address = $"{member.Aderess.BuildingNumber}-{member.Aderess.Street}-{member.Aderess.City}",
            //    PlanName = member.MemberShips.FirstOrDefault()?.Plan.Name,
            //    MemberShipStatus = member.MemberShips.FirstOrDefault()?.Status,
            //    MemberShipStartDate = member.MemberShips.FirstOrDefault()?.StartDate.ToString(),
            //    MemberShipEndDate = member.MemberShips.FirstOrDefault()?.EndDate.ToString()


            //};

        }
    }
}
