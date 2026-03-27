using Microsoft.EntityFrameworkCore;
using VitalTrack.Api.Models;

namespace VitalTrack.Api.Data
{
    public class VitalTrackDbContext : DbContext
    {
        public VitalTrackDbContext(DbContextOptions<VitalTrackDbContext> options) : base(options) { }

        // On définit nos tables ici
        public DbSet<User> Users { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutLog> WorkoutLogs { get; set; }
    }
}