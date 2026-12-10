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
        private readonly IMemberShipRepository _membershipRepo;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;
        private const string PhotosFolder = "MembersPictures";

        public MemberService( IMemberRepository memberRepo,
                                 IMemberShipRepository membershipRepo,
                                 IAttachmentService attachmentService,
                                  IMapper mapper) { 
        
        _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _attachmentService = attachmentService;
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
            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);
            if (string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.Photo = photo;

            var result = await _memberRepo.AddAsync(member, ct);
            if (result == 0)
                _attachmentService.Delete(photo, PhotosFolder);
            return result > 0;


        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null)
                return false;
            var HascurrentMembership= await _membershipRepo.AnyAsync(Mb=>Mb.MemberId==id && Mb.EndDate == DateTime.Now, ct);
            if(HascurrentMembership)
                return false;

          var result =   await _memberRepo.DeleteAsync(member, ct) > 0;
            if(result)
                _attachmentService.Delete(member.Photo, PhotosFolder);
            return result;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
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

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M=>M.Id ==id ,false, ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
          

        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if(member is null ) 
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map<UpdateMemberViewModel, Member>(model, member);

            var result = await _memberRepo.UpdateAsync(ct);

            return result > 0;



        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(id, ct);
        }

    }
}
