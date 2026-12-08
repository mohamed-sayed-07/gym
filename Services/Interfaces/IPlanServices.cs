using Gym_Mangement_System.Entities;
using Gym_Mangement_System.ViewModels.PlanVms;

namespace Gym_Mangement_System.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModels?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModels updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleStatus(int id, CancellationToken ct=default);
    }
}
