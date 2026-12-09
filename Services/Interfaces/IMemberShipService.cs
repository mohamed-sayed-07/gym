using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.ViewModels.Membershipvms;
using Gym_Mangement_System.ViewModels.NewFolder;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Services.Interfaces
{
    public interface IMemberShipService
    {
        public  Task<IEnumerable<MemberShipViewModel>>GetAllMemberShip(CancellationToken ct = default);
        public Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownMenuAsnyc(CancellationToken ct);
        public  Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShipViewModel, CancellationToken ct);
        public Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownMenuAsnyc(CancellationToken ct);
        public Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct);


    }

}
