namespace VitalTrack.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public double? CurrentWeight { get; set; }
        public int? GoalCalories { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}