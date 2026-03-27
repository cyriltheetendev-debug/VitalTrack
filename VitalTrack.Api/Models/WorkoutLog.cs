namespace VitalTrack.Api.Models
{
    public class WorkoutLog
    {
        public int Id { get; set; }
        public int WorkoutId { get; set; }
        public int ExerciseId { get; set; }

        public int Sets { get; set; }
        public int Reps { get; set; }
        public double WeightKgs { get; set; }

        // Navigation properties (EF Core les utilise pour les JOINS)
        public Workout? Workout { get; set; }
        public Exercise? Exercise { get; set; }
    }
}