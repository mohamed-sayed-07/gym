using Gym_Mangement_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym_Mangement_System.ViewModels.Trainer
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage="Name Is Required")]
        [Display(Name="FullName")]
        [StringLength(50,MinimumLength=3,ErrorMessage="Name Must Be Between 3 and 50 Characters")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage="Email Is Required")]
        [EmailAddress(ErrorMessage="Invalid Email Address")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage="Phone Number Is Required")]
        [Phone(ErrorMessage="Invalid Phone Number")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; } = default!;
        [Required(ErrorMessage="Specialties Is Required")]
        public Specialties Specialties { get; set; }= default!;
        [Required(ErrorMessage="Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender value.")]
        public Gender gender { get; set; }
        [Required(ErrorMessage = "BuildingNumber is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Building number must be a positive integer.")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, ErrorMessage = "Street cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces.")]
        public string Street { get; set; } = default!;
        [Required(ErrorMessage = "City is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City cannot exceed 50 characters.")]
        public string City { get; set; } = default!;
        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; } = default!;

    }
}
