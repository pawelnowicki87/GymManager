namespace GymManager.Domain.Entities
{
    public class EmployeeEvent
    {
        public int Id { get; set; }
        public DateTime DateTimeStart { get; set; }
        public DateTime? DateTimeEnd { get; set; }
        public bool IsFullDay { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserId { get; set; }
        public ApplicationUser user { get; set; }


    }
}