using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Charts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.Membershipvms;
using Gym_Mangement_System.ViewModels.NewFolder;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Services.classes
{
    public class MemberShipService : IMemberShipService
    {
        private IMembershipRepository _MembershipRepository { get; }
        private IMapper _Mapper { get; }
       private IMemberRepository _MemberRepository { get; }
       private IPlanRepository _PlanRepository { get; }

        public MemberShipService(IMembershipRepository membershipRepository,IMapper mapper,IMemberRepository memberRepository,IPlanRepository planRepository) 
        {
            _MembershipRepository = membershipRepository;
            _Mapper = mapper;
            _MemberRepository = memberRepository;
            _PlanRepository = planRepository;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShip(CancellationToken ct = default)
        {
            var memberships = await _MembershipRepository.GetAllMemberShipWithMemberAndPlans(ct:ct);
         var membershipviewmodel=  _Mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            return membershipviewmodel;
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownMenuAsnyc(CancellationToken ct)
        {
            var Plans = await _PlanRepository.GetAllAsync(P=>P.IsActive==true,ct);
            return _Mapper.Map<IEnumerable<PlanSelectListViewModel>>(Plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownMenuAsnyc(CancellationToken ct)
        {
            var Members =await  _MemberRepository.GetAllAsync(ct);

            return _Mapper.Map<IEnumerable<MemberSelectListViewModel>>(Members);
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShipViewModel, CancellationToken ct)
        {
            if (!await _MemberRepository.Anyasync(m => m.Id == createMemberShipViewModel.MemberId,ct:ct))
            {
                return false;
            }
           var Plans= await _PlanRepository.GetplanByIdAsync(createMemberShipViewModel.PlanId, ct: ct);
            if(Plans==null || !Plans.IsActive)
            {
                return false;
            }
            var StartDate = createMemberShipViewModel.StartDate ?? DateTime.Now;
            if (StartDate < DateTime.Now.Date)
            {
                return false;
            }

            var latestEndDate = await _MembershipRepository.GetLatestEndDateAsync(createMemberShipViewModel.MemberId, DateTime.Now, ct);
            if(latestEndDate.HasValue && StartDate< latestEndDate.Value)
            {
                StartDate = latestEndDate.Value;
            }
            //ADD MemberShip
            var membership = new Membership
            {
                memberId = createMemberShipViewModel.MemberId,
                PlanID = createMemberShipViewModel.PlanId,
                StartDate = StartDate,
                EndDate = StartDate.AddDays(Plans.DurationDays)
            };
            return await _MembershipRepository.AddAsync(membership) > 0;

        }
        public async Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct)
        {
            var membership = await _MembershipRepository.FirstORDefault(Mp => Mp.memberId == memberId && Mp.EndDate > DateTime.Now, ct);
            if (membership is null)
                return false;
            if (membership.StartDate > DateTime.Now)
            {
                // upcoming ==> Delete
                await _MembershipRepository.DeleteAsync(membership, ct);
            }
                //Active
                //update
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
               return  await _MembershipRepository.updateAsync(ct)>0;
        }
    }
}
