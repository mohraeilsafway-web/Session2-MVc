using AutoMapper;

using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.MemberShip;
using GymManagementSystem.ViewModels.Sessions;
using GymManagementSystem.ViewModels.Trainer;
using System.Net;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapMemberShip();
            MapSession();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                      .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));
                      
                       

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

            CreateMap<Member, UpdateMemberViewModel>()
                     .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Aderess.BuildingNumber))
                     .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Aderess.Street))
                     .ForMember(dest => dest.City, options => options.MapFrom(src => src.Aderess.City));

            CreateMap<UpdateMemberViewModel, Member>()
                    .ForMember(dest => dest.Name, options => options.Ignore())
                    .AfterMap((src, dest) =>
                    {
                        dest.Aderess.BuildingNumber = src.BuildingNumber;
                        dest.Aderess.Street = src.Street;
                        dest.Aderess.City = src.City;
                        dest.UpdatetAt = DateTime.Now;
                    });
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.Specialities.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Aderess.BuildingNumber}-{src.Aderess.Street}-{src.Aderess.City}"));
                 

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.Specialities.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Aderess.BuildingNumber}-{src.Aderess.Street}-{src.Aderess.City}"))
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                 .ForMember(dest => dest.HireDate, options => options.MapFrom(src => src.HireDate.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                     .ForMember(dest => dest.Aderess, opt => opt.MapFrom(src => new Aderess
                     {
                         BuildingNumber = src.BuildingNumber,
                         City = src.City,
                         Street = src.Street
                     }));

            CreateMap<Trainer, EditTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Aderess.BuildingNumber))
                 .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Aderess.Street))
                  .ForMember(dest => dest.City, options => options.MapFrom(src => src.Aderess.City));



            CreateMap<EditTrainerViewModel, Trainer>()
                    .ForMember(dest => dest.Name, options => options.Ignore())
                    .ForMember(dest => dest.Aderess, opt => opt.MapFrom(src => new Aderess
                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }))
                    .AfterMap((src, dest) =>
                    {
                        dest.UpdatetAt = DateTime.Now;
                    });
        }

        private void MapMemberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dest => dest.PlaneName, options => options.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.MemberName, options => options.MapFrom(src => src.Member.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.TimeRangeDisplay, opt => opt.Ignore());

            CreateMap<Trainer, TrainerSelectListViewModel>();
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();

        }
    }
}
