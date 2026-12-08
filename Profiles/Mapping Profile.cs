using AutoMapper;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.ViewModels.MemberVms;
using Gym_Mangement_System.ViewModels.NewFolder;
namespace Gym_Mangement_System.NewFolder
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.gender.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.address.BuildingNumber}-{src.address.Street}-{src.address.City}-"))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Plan.Name : null))
                .ForMember(dest => dest.MemberShipstatus, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null))
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToString() : null))
                .ForMember(dest => dest.MemberShipEndDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToString() : null));
            CreateMap<Member, EditMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.address.City));
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
            CreateMap<EditMemberViewModel, Member>()
                .ForMember(dest => dest.address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                })).ForMember(d=>d.Name,opt=>opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.address.BuildingNumber = src.BuildingNumber;
                    dest.address.Street = src.Street;
                    dest.address.City = src.City;
                    dest.UpdatedAt=DateTime.Now;
                });
            CreateMap<Membership, MemberShipViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.member.Name));
        }
    }
}
