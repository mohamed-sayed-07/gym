using System.ComponentModel.DataAnnotations;

namespace Gym_Mangement_System.ViewModels.Membershipvms
{
    public class CreateMemberShipViewModel
    {

        [Required(ErrorMessage="Please Choose A Plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [Required(ErrorMessage="Please Choose A member")]
        [Display(Name = "Member")]

        public int MemberId { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
