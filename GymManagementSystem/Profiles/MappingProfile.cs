using AutoMapper;

using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                      .ForMember(dest => dest.Gender, options => options.MapFrom(src=>src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                     .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                     .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                     .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Aderess.BuildingNumber}-{src.Aderess.Street}-{src.Aderess.City}"))
                      .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Plan.Name))
                      .ForMember(dest => dest.MemberShipStatus, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Status))
                      .ForMember(dest => dest.MemberShipStartDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().StartDate.ToString()))
                      .ForMember(dest => dest.MemberShipEndDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().EndDate.ToString()));



            CreateMap<CreateMemberViewModel, Member>()
                    .ForMember(dest => dest.Aderess, options => options.MapFrom(src => new Aderess()
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City,

                    }));

        }
    }
}
