using Gym_Mangement_System.Entities;

namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?>GetplanByIdAsync(int id,CancellationToken ct=default);
        Task<int> UpdateAsync( CancellationToken ct=default!);

    }
}
