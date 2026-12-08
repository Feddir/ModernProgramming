namespace FitnessTracker.Api
{
    public record CreateWorkoutRequest(
            string Title,
            Guid? AthleteId = null,
            bool StartImmediately = true,
            List<CreateSetRequest>? Sets = null
        );
}
