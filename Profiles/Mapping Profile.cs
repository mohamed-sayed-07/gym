using AutoMapper;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.ViewModels.Membershipvms;
using Gym_Mangement_System.ViewModels.MemberVms;
using Gym_Mangement_System.ViewModels.NewFolder;
using Gym_Mangement_System.ViewModels.Trainer;

namespace Gym_Mangement_System.NewFolder
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    src.address != null
                        ? $"{src.address.BuildingNumber}-{src.address.Street}-{src.address.City}"
                        : string.Empty))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.FirstOrDefault()!.Plan.Name
                        : null))
                .ForMember(dest => dest.MemberShipstatus, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.FirstOrDefault() != null
                        ? src.MemberSubscriptions.FirstOrDefault()!.Status
                        : null))
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.FirstOrDefault() != null
                        ? src.MemberSubscriptions.FirstOrDefault()!.StartDate.ToShortDateString()
                        : null))
                .ForMember(dest => dest.MemberShipEndDate, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.FirstOrDefault() != null
                        ? src.MemberSubscriptions.FirstOrDefault()!.EndDate.ToShortDateString()
                        : null));

            CreateMap<Member, EditMemberViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.address != null ? src.address.BuildingNumber : default))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.address != null ? src.address.Street : string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.address != null ? src.address.City : string.Empty));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<EditMemberViewModel, Member>()
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.address ??= new Address();
                    dest.address.BuildingNumber = src.BuildingNumber;
                    dest.address.Street = src.Street;
                    dest.address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });

            CreateMap<Membership, MemberShipViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.member.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<Trainer, TrainerViewModel>()
               .ForMember(dest => dest.address, opt => opt.MapFrom(src => $"{src.address.BuildingNumber}-{src.address.Street}-{src.address.City}"));


            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    }));

        }
    }
}