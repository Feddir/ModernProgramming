namespace FitnessTracker.Api
{
    public record ExerciseDto(string Name, List<CreateSetRequest> Sets);
}
