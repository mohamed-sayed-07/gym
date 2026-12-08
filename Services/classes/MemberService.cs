using AutoMapper;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.MemberVms;

namespace Gym_Mangement_System.Services.classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _MemberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _memberShipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper mapper, IMembershipRepository memberShipRepository)
        {
            _MemberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members=await _MemberRepository.GetAllAsync(ct);
            var membersViewModel = members.Select(m => new MemberViewModel
            {
                id = m.Id,
                name = m.Name,
                Email = m.Email,
                Phone = m.PhoneNumber,
                Gender = m.gender.ToString()
            });
            return membersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberid, CancellationToken ct = default)
        {
            var Now= DateTime.Now;
          var member= await _MemberRepository.GetbyIdAsync(memberid, Now, ct);
            if (member == null)
            {
                return null;
            }
            var memberDetailsViewmodel = new MemberDetailsViewModel()
            {
                id = member.Id,
                name = member.Name,
                Email = member.Email,
                Phone = member.PhoneNumber,
                Gender = member.gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.address.BuildingNumber}-{member.address.Street}- {member.address.City}",
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
                MemberShipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MemberShipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MemberShipstatus = member.MemberSubscriptions.FirstOrDefault()?.Status
            };
            return memberDetailsViewmodel;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createmember, CancellationToken ct = default)
        {
           if( await _MemberRepository.Anyasync(M=>M.Email== createmember.Email))
            {
                return false;
            }
            if (await _MemberRepository.Anyasync(M => M.PhoneNumber == createmember.Phone))
            {
                return false;
            }
            var member = new Member
            {
                Name = createmember.FullName,
                PhoneNumber = createmember.Phone,
                Email = createmember.Email,
                DateOfBirth = createmember.DateOfBirth,
                gender = createmember.Gender,
                address = new Address() { BuildingNumber=createmember.BuildingNumber,Street= createmember.Street, City=createmember.City }

            };
            return await _MemberRepository.AddAsync(member,ct)>0;

        }

    }
}
