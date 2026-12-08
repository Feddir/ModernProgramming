using FitnessTracker.Api;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Interface;
using FitnessTracker.Domain.Services;
using FitnessTracker.Domain.Enums;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InMemoryRepository<Workout>>();
builder.Services.AddSingleton<ConsoleProgressReporter>();
builder.Services.AddSingleton<InMemoryProgressReporter>();
builder.Services.AddSingleton<IProgressReporter>(sp => sp.GetRequiredService<ConsoleProgressReporter>());
builder.Services.AddTransient<WorkoutApplicationService>(); builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
static WorkoutResponse ToResponse(Workout w) => new(
    w.Id,
    w.Title,
    w.Status,
    w.TotalVolume,
    w.Exercises.Select(e => new ExerciseDto(
        e.Name,
        e.Sets.Select(s => new CreateSetRequest(s.Weight, s.Repetitions)).ToList()
    )).ToList()
);

app.MapGet("/workouts", (InMemoryRepository<Workout> repository) =>
{
    var items = repository.GetAll().Select(ToResponse).ToList();
    return Results.Ok(items);
});

app.MapGet("/workouts/{id:guid}", (Guid id, InMemoryRepository<Workout> repository) =>
{
    var workout = repository.GetAll().FirstOrDefault(w => w.Id == id);
    if (workout is null)
        return Results.NotFound(new { message = $"Тренування {id} не знайдено." });

    return Results.Ok(ToResponse(workout));
});

app.MapPost("/workouts", (CreateWorkoutRequest request, InMemoryRepository<Workout> repository) =>
{
    try
    {
        var workout = new Workout(request.Title);

        if (request.Exercises is not null)
        {
            foreach (var exReq in request.Exercises)
            {
                var exercise = new Exercise(exReq.Name);
                if (exReq.Sets is not null)
                {
                    foreach (var setReq in exReq.Sets)
                    {
                        exercise.AddSet(setReq.Weight, setReq.Repetitions);
                    }
                }
                workout.AddExercise(exercise);
            }
        }

        if (request.StartImmediately)
        {
            workout.Start();
        }

        repository.Add(workout);
        return Results.Created($"/workouts/{workout.Id}", ToResponse(workout));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/workouts/{id:guid}/complete", (
    Guid id,
    InMemoryRepository<Workout> repository,
    WorkoutApplicationService service) =>
{
    var workout = repository.GetAll().FirstOrDefault(w => w.Id == id);
    if (workout is null)
        return Results.NotFound(new { message = $"Тренування {id} не знайдено." });

    if (workout.Status == WorkoutStatus.Completed)
        return Results.Conflict(new { message = "Тренування вже завершено." });

    if (workout.Status != WorkoutStatus.InProgress)
        return Results.BadRequest(new { message = $"Тренування зі статусом {workout.Status} не можна завершити." });

    bool completed = service.CompleteWorkout(workout);
    if (!completed)
        return Results.Conflict(new { message = "Не вдалося завершити тренування." });

    return Results.Ok(ToResponse(workout));
});

app.Run();