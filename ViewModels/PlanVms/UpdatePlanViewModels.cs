using System.ComponentModel.DataAnnotations;

namespace Gym_Mangement_System.ViewModels.PlanVms
{
    public class UpdatePlanViewModels
    {
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Duration Days Required")]
        [Range(1, 365, ErrorMessage = "Duration Days must between 1 and 365")]
        public int DurationDays { get; set; }
        [Range(0.1, 10000, ErrorMessage = "Price must be greater Than 0")]
        public decimal Price { get; set; }
    }
}
