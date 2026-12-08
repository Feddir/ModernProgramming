using FitnessTracker.Api;
using FitnessTracker.Api.Persistence;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Interface;
using FitnessTracker.Domain.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FitnessDb")
    ?? "Data Source=fitnesstracker.db";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<FitnessDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddSingleton<ConsoleProgressReporter>();
builder.Services.AddSingleton<IProgressReporter>(sp => sp.GetRequiredService<ConsoleProgressReporter>());
builder.Services.AddTransient<WorkoutApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/workouts", async (FitnessDbContext db) =>
{
    var workouts = await db.Workouts
        .Include(w => w.Sets)
        .ToListAsync();

    var result = workouts.Select(w => new WorkoutResponse(
        w.Id,
        w.Title,
        w.Status,
        w.Sets.Sum(s => s.Weight * s.Repetitions),
        w.Sets.Select(s => new ExerciseDto(s.ExerciseName, s.Weight, s.Repetitions)).ToList()
    )).ToList();

    return Results.Ok(result);
});

app.MapPost("/workouts", async (CreateWorkoutRequest request, FitnessDbContext db) =>
{
    try
    {
        var workout = new Workout(request.Title);
        if (request.StartImmediately)
            workout.Start();

        var sets = new List<ExerciseSetRow>();
        if (request.Sets is not null)
        {
            foreach (var s in request.Sets)
            {
                var ex = new Exercise(s.ExerciseName);
                ex.AddSet(s.Weight, s.Repetitions);
                workout.AddExercise(ex);

                sets.Add(new ExerciseSetRow
                {
                    WorkoutId = workout.Id,
                    ExerciseName = s.ExerciseName,
                    Weight = s.Weight,
                    Repetitions = s.Repetitions
                });
            }
        }

        var row = new WorkoutRow
        {
            Id = workout.Id,
            AthleteId = request.AthleteId ?? Guid.NewGuid(),
            Title = workout.Title,
            Status = workout.Status,
            Sets = sets
        };

        db.Workouts.Add(row);
        await db.SaveChangesAsync();

        var response = new WorkoutResponse(
            row.Id,
            row.Title,
            row.Status,
            row.Sets.Sum(s => s.Weight * s.Repetitions),
            row.Sets.Select(s => new ExerciseDto(s.ExerciseName, s.Weight, s.Repetitions)).ToList()
        );

        return Results.Created($"/workouts/{row.Id}", response);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.Run();
