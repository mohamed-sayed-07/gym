using Gym_Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>?Predicate=null,CancellationToken ct = default);
        Task<Plan?>GetplanByIdAsync(int id,CancellationToken ct=default);
        Task<int> UpdateAsync( CancellationToken ct=default!);

    }
}
