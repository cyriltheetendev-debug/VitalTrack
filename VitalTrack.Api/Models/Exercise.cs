namespace VitalTrack.Api.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? MuscleGroup { get; set; }
        public string? Description { get; set; }

        // Relation : Un exercice peut être présent dans plusieurs logs
        public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();
    }
}