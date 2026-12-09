using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.PlanVms;

namespace Gym_Mangement_System.Services.classes
{
    public class PlanServices : IPlanServices
    {
        private IPlanRepository _planerpository;
        private IMembershipRepository _membershipRepository;

        public PlanServices(IPlanRepository planRepository, IMembershipRepository membership)
        {
            _planerpository = planRepository;
            _membershipRepository = membership;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {

            var plans = await _planerpository.GetAllAsync(ct:ct);
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return planViewModels;
        }

        public async Task<UpdatePlanViewModels?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planerpository.GetplanByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                return null;
            }
            var hasActivemembership = await _membershipRepository.Anyasync(x => x.PlanID == id && x.EndDate > DateTime.Now, ct);
            if (hasActivemembership)
            {
                return null;
            }
            var PlanViewModel = new UpdatePlanViewModels
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return PlanViewModel;
        }

       
        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModels updatedPlan, CancellationToken ct = default)
        {


            var plan = await _planerpository.GetplanByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                return false;
            }
            var hasactivemembership = await _membershipRepository.Anyasync(c => c.PlanID == id && c.EndDate > DateTime.Now, ct);
            if (hasactivemembership)
            {
                return false;
            }

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            return await _planerpository.UpdateAsync(ct) > 0;
            
        }
        public async Task<bool> ToggleStatus(int id, CancellationToken ct = default)
        {
            var plan = await _planerpository.GetplanByIdAsync(id, ct);
            if(plan is null)
            {
                return false;
            }
         
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return  await _planerpository.UpdateAsync(ct) > 0;
        }

    }
}
