using FitnessTracker.Domain;
using FitnessTracker.Domain.Services;

var progressService = new ProgressService();
var loggingService = new LoggingService();

var workout = new Workout("Силовий день");
workout.WorkoutCompleted += progressService.OnWorkoutCompleted;
workout.WorkoutCompleted += loggingService.OnWorkoutCompleted;

var benchPress = new Exercise("Жим лежачи");
workout.AddExercise(benchPress);
workout.Start();
workout.AddSetToExercise(benchPress, 100, 8);
workout.Complete();

try
{
    var badExercise = new Exercise("   ");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Перехоплено ArgumentException: {ex.Message}");
}

try
{
    workout.AddSetToExercise(benchPress, -10, 5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Перехоплено ArgumentOutOfRangeException (вага): {ex.Message}");
}

try
{
    workout.AddSetToExercise(benchPress, 80, 0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Перехоплено ArgumentOutOfRangeException (повторення): {ex.Message}");
}

try
{
    workout.Start();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Перехоплено InvalidOperationException (Start): {ex.Message}");
}

try
{
    workout.AddSetToExercise(benchPress, 120, 5);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Перехоплено InvalidOperationException (AddSet): {ex.Message}");
}

Console.WriteLine($"Стан тренування: {workout.Status}");
Console.WriteLine($"Кількість підходів у '{benchPress.Name}': {benchPress.Sets.Count} (дані не пошкоджено)");

Console.WriteLine("\nВведіть цільову кількість повторень (або натисніть Enter для тестового вводу):");
string? rawInput = Console.ReadLine();
string inputToParse = string.IsNullOrWhiteSpace(rawInput) ? "abc" : rawInput;

if (int.TryParse(inputToParse, out int parsedReps) && parsedReps > 0)
{
    Console.WriteLine($"Успішно розпарсено повторення: {parsedReps}");
}
else
{
    Console.WriteLine($"Некоректне числове введення '{inputToParse}' оброблено через TryParse без падіння програми.");
}

Func<Workout, double> volumeCalculator = w =>
    w.Exercises.Sum(e => e.Sets.Sum(s => (double)s.Weight * s.Repetitions));
Console.WriteLine($"{workout.GetSummary()} | Об'єм: {volumeCalculator(workout)} кг | HighVolume: {workout.IsHighVolume(volumeCalculator)}");