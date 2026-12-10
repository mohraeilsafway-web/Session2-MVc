namespace GymManagementSystem.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }

        public TimeSpan Duration => EndDate - StartDate;

        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";

        public string Status
        {
            get
            {
                var now = DateTime.Now;
                if (now < StartDate) return "Upcoming";
                if (now > EndDate) return "Completed";
                return "Ongoing";
            }


        }
    }
}