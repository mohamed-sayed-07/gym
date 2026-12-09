using Gym_Mangement_System.Entities;
using System.Linq.Expressions;
namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentOrupcomingPlan(int MemberId, DateTime now, CancellationToken ct);
    }
}
