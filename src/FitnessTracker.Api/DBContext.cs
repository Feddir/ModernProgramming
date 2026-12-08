using FitnessTracker.Domain.Enums;  
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Api.Persistence
{
    public class WorkoutRow
    {
        public Guid Id { get; set; }
        public Guid AthleteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public WorkoutStatus Status { get; set; }
        public List<ExerciseSetRow> Sets { get; set; } = new();
    }

    public class ExerciseSetRow
    {
        public int Id { get; set; }
        public Guid WorkoutId { get; set; }
        public WorkoutRow? Workout { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int Repetitions { get; set; }
        public double Weight { get; set; }
    }

    public class FitnessDbContext : DbContext
    {
        public FitnessDbContext(DbContextOptions<FitnessDbContext> options) : base(options)
        {
        }

        public DbSet<WorkoutRow> Workouts => Set<WorkoutRow>();
        public DbSet<ExerciseSetRow> ExerciseSets => Set<ExerciseSetRow>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkoutRow>(entity =>
            {
                entity.HasKey(w => w.Id);
                entity.Property(w => w.Title).IsRequired();
                entity.HasMany(w => w.Sets)
                    .WithOne(s => s.Workout)
                    .HasForeignKey(s => s.WorkoutId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ExerciseSetRow>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.ExerciseName).IsRequired();
            });
        }
    }
}