
using FitnessTracker.Domain.Enums;

namespace FitnessTracker.Domain
{
    public class Workout
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Title { get; init; }
        public WorkoutStatus Status { get; private set; } = WorkoutStatus.Planned;
        private readonly List<Exercise> _exercises = new List<Exercise>();
        public IReadOnlyCollection<Exercise> Exercises => _exercises.AsReadOnly();
        public event Action<Workout>? WorkoutCompleted;
        public double TotalVolume => _exercises.Sum(e => e.CalculateVolume());
        public Workout(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Назва тренування не може бути порожньою.", nameof(title));

            Title = title.Trim();
        }

        public void AddExercise(Exercise exercise)
        {
            ArgumentNullException.ThrowIfNull(exercise);

            if (Status == WorkoutStatus.Completed)
                throw new InvalidOperationException("Неможливо додавати вправи або підходи до завершеного тренування.");
            if (Status == WorkoutStatus.Cancelled)
                throw new InvalidOperationException("Неможливо змінювати скасоване тренування.");

            _exercises.Add(exercise);
        }
        public void AddSetToExercise(Exercise exercise, double weight, int reps)
        {
            ArgumentNullException.ThrowIfNull(exercise);

            if (Status == WorkoutStatus.Completed)
                throw new InvalidOperationException("Неможливо додавати підходи до завершеного тренування.");
            if (Status == WorkoutStatus.Cancelled)
                throw new InvalidOperationException("Неможливо додавати підходи до скасованого тренування.");

            exercise.AddSet(weight, reps);
        }
        public void Start()
        {
            if (Status == WorkoutStatus.Completed || Status == WorkoutStatus.Cancelled)
                throw new InvalidOperationException("Неможливо розпочати завершене або скасоване тренування.");

            Status = WorkoutStatus.InProgress;
        }

        public void Complete()
        {
            if (Status != WorkoutStatus.InProgress)
                throw new InvalidOperationException("Можна завершити лише тренування, яке зараз виконується.");

            Status = WorkoutStatus.Completed;
            WorkoutCompleted?.Invoke(this);
        }

        public void Cancel()
        {
            if (Status == WorkoutStatus.Completed)
                throw new InvalidOperationException("Неможливо скасувати вже завершене тренування.");

            Status = WorkoutStatus.Cancelled;
        }

        public string GetWorkoutStatusDescription() => Status switch
        {
            WorkoutStatus.Planned => "Заплановане тренування",
            WorkoutStatus.InProgress => "Тренування триває",
            WorkoutStatus.Completed => "Тренування успішно завершено",
            WorkoutStatus.Cancelled => "Тренування скасовано",
             _ => "Невідомий статус"
        };

        public string EvaluateVolumeCategory(double totalVolume) => this switch
        {
            { Status: WorkoutStatus.Completed } when totalVolume >= 5000 => "HighVolumeWorkout",
            _ when totalVolume >= 1000 => "MediumVolumeWorkout",
            _ => "LightVolumeWorkout"
        };
    }
}
