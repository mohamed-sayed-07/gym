using Gym_Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMemberShipWithMemberAndPlans(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId,DateTime now, CancellationToken ct = default);

    }
}