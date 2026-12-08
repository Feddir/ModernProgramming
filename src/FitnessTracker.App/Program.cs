using FitnessTracker.Domain;
using FitnessTracker.Domain.Interface;
using FitnessTracker.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<ConsoleProgressReporter>();
builder.Services.AddSingleton<InMemoryProgressReporter>();
builder.Services.AddSingleton<IProgressReporter>(sp => sp.GetRequiredService<ConsoleProgressReporter>());
builder.Services.AddTransient<WorkoutApplicationService>();

using var host = builder.Build();

var service = host.Services.GetRequiredService<WorkoutApplicationService>();
var memoryReporter = host.Services.GetRequiredService<InMemoryProgressReporter>();

var workout = new Workout("Силове тренування");
var bench = new Exercise("Жим лежачи");
bench.AddSet(100, 10);
workout.AddExercise(bench);
workout.Start();

service.CompleteWorkout(workout);
memoryReporter.Report($"Записано в пам'ять обсяг: {workout.TotalVolume} кг");

service.CompleteWorkout(workout);