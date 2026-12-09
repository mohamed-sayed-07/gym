using System.ComponentModel.DataAnnotations;

namespace Gym_Mangement_System.ViewModels.Trainer
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Specialties { get; set; } = default!;
       public string address { get; set; } = default!;
    }
}
