namespace FitnessTracker.Api
{
    public record CreateWorkoutRequest(
            string Title,
            bool StartImmediately = true,
            List<CreateExerciseRequest>? Exercises = null
        );
}
