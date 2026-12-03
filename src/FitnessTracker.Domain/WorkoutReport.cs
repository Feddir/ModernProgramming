using FitnessTracker.Domain.Enums;

namespace FitnessTracker.Domain
{
    public record WorkoutReport(
         Guid WorkoutId,
         string AthleteName,
         WorkoutStatus Status,
         int ExercisesCount,
         double TotalVolume
     );
}
