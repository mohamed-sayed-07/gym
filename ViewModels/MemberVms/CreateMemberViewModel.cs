using Gym_Mangement_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym_Mangement_System.ViewModels.MemberVms
{
    public class CreateMemberViewModel
    {
        IFormFile? Media { get; set; }
        [Required(ErrorMessage="Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string FullName { get; set; } = default!;
        [Required(ErrorMessage="Email is required")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [EmailAddress(ErrorMessage= "Invalid Email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage="Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid phone number format.")]
        public string Phone { get; set; } = default!;
        [Required(ErrorMessage="Date of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage="Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender value.")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage= "BuildingNumber is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Building number must be a positive integer.")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage="Street is required")]
        [StringLength(100, ErrorMessage = "Street cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces.")]
        public string Street { get; set; } = default!;
        [Required(ErrorMessage="City is required")]
        [StringLength(50,MinimumLength=2, ErrorMessage = "City cannot exceed 50 characters.")]
        public string City { get; set; } = default!;
    }                                      
}
