namespace FitnessTracker.Api
{
    public record CreateExerciseRequest(string Name, List<CreateSetRequest>? Sets);
}
