using System.Net.Http.Json;
using System.Text.Json;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Enums;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .Build();

string path = config["Storage:WorkoutReportPath"] ?? "report.json";
string baseUrl = config["ExternalApi:BaseUrl"] ?? "https://jsonplaceholder.typicode.com/";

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
Console.WriteLine("\nПотенційні учасники тренувань:");

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/")
};

var directory = new ExternalContactDirectory(httpClient);
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var users = await Task.WhenAll(
    directory.GetUserAsync(1, cts.Token),
    directory.GetUserAsync(2, cts.Token),
    directory.GetUserAsync(3, cts.Token)
);

foreach (var user in users)
{
    if (user != null)
        Console.WriteLine($"{user.Id}. {user.Name} — {user.Email}");
}