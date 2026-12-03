using System.Text.Json;
using Microsoft.Extensions.Configuration;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Enums;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .Build();

string path = config["Storage:WorkoutReportPath"] ?? "report.json";

var athlete = new Athlete { Name = "Олександр", Email = "alex@mail.com" };
var reports = new List<WorkoutReport>();

for (int i = 1; i <= 5; i++)
{
    var w = new Workout($"Тренування {i}");
    var ex = new Exercise("Жим");
    ex.AddSet(50 * i, 10);
    w.AddExercise(ex);
    w.Start();
    if (i != 4) w.Complete(); else w.Cancel();
    athlete.AddWorkout(w);

    reports.Add(new WorkoutReport(w.Id, athlete.Name, w.Status, w.Exercises.Count, w.TotalVolume));
}

File.WriteAllText(path, JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true }));

if (!File.Exists(path))
{
    Console.WriteLine($"Файл не знайдено: {path}");
}
else
{
    try
    {
        string json = File.ReadAllText(path);
        var loaded = JsonSerializer.Deserialize<List<WorkoutReport>>(json);

        if (loaded != null)
        {
            foreach (var r in loaded)
                Console.WriteLine($"{r.AthleteName} | {r.Status} | Вправ: {r.ExercisesCount} | Об'єм: {r.TotalVolume}");

            var completed = loaded.Where(r => r.Status == WorkoutStatus.Completed).ToList();
            Console.WriteLine($"Завершених: {completed.Count}, сумарний об'єм: {completed.Sum(r => r.TotalVolume)}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка читання/JSON ({path}): {ex.Message}");
    }
}

const string missingFile = "no-such-file.json";
if (!File.Exists(missingFile))
{
    Console.WriteLine($"Файл не знайдено: {missingFile}");
}

const string badFile = "bad.json";
File.WriteAllText(badFile, "{bad json");

if (!File.Exists(badFile))
{
    Console.WriteLine($"Файл не знайдено: {badFile}");
}
else
{
    try
    {
        string badJson = File.ReadAllText(badFile);
        _ = JsonSerializer.Deserialize<List<WorkoutReport>>(badJson);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка читання/JSON ({badFile}): {ex.Message}");
    }
}