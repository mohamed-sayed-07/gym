using AutoMapper;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.NewFolder;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Services.classes
{
    public class MemberShipService : IMemberShipService
    {
        private IMembershipRepository _MembershipRepository { get; }
        private IMapper _Mapper { get; }

        public MemberShipService(IMembershipRepository membershipRepository,IMapper mapper) 
        {
            _MembershipRepository = membershipRepository;
            _Mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShip(CancellationToken ct = default)
        {
            var memberships = await _MembershipRepository.GetAllMemberShipWithMemberAndPlans(ct:ct);
         var membershipviewmodel=  _Mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            return membershipviewmodel;
        }
    }
}
