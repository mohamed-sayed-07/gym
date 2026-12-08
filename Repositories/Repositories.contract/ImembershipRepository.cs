using Gym_Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMemberShipWithMemberAndPlans(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);

    }
}