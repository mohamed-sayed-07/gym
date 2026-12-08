namespace Gym_Mangement_System.ViewModels.MemberVms
{
    public class MemberDetailsViewModel: MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName{ get; set; } = default!;
        public string? MemberShipstatus { get; set; } = default!;
        public string? MemberShipStartDate { get; set; } = default!;
        public string? MemberShipEndDate { get; set; } = default!;
    }
}
