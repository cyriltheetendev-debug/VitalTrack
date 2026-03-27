namespace VitalTrack.Api.Models
{
    public class Workout
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime WorkoutDate { get; set; } = DateTime.Now;
        public string? Note { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();
    }
}