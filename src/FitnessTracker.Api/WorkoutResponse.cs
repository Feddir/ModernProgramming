using FitnessTracker.Domain.Enums;

namespace FitnessTracker.Api
{
    public record WorkoutResponse(
            Guid Id,
            string Title,
            WorkoutStatus Status,
            double TotalVolume,
            List<ExerciseDto> Exercises
        );
}
