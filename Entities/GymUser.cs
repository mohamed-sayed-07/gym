using Gym_Mangement_System.Entities.Enums;

namespace Gym_Mangement_System.Entities
{
    public abstract class GymUser:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Gender gender { get; set; }
        public Address address { get; set; }= default!;
    }
}
