using Gym_Mangement_System.Entities.Enums;

namespace Gym_Mangement_System.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate {  get; set; }
        public Specialties Specialties {  get; set; }
        public ICollection<Session> Sessions { get; set; }  
    }
}
