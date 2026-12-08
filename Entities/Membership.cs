namespace Gym_Mangement_System.Entities
{
    public class Membership:BaseEntity
    {
        public DateTime StartDate {  get; set; }
        public DateTime EndDate { get; set; }
        public Member member { get; set; } = default!;
        public int memberId { get; set; }

        public Plan Plan { get; set; } = default!;
        public int PlanID { get; set; }
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate > DateTime.Now ? "Active" : "Expired";

    }
}
