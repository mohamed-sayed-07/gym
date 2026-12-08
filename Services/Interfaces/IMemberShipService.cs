using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.ViewModels.NewFolder;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>>GetAllMemberShip(CancellationToken ct = default);
    }

}
