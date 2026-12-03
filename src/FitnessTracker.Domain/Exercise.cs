
namespace FitnessTracker.Domain
{
    public class Exercise
    {
        public string Name { get; init; }

        private readonly List<ExerciseSet> _sets = new List<ExerciseSet>();
        public IReadOnlyCollection<ExerciseSet> Sets => _sets.AsReadOnly();

        public Exercise(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва вправи не може бути порожньою.", nameof(name));

            Name = name.Trim();
        }

        public void AddSet(double weight, int repetitions)
        {
            var set = new ExerciseSet(weight, repetitions);
            _sets.Add(set);
        }

        public void RemoveSet(ExerciseSet set)
        {
            _sets.Remove(set);
        }
        public double CalculateVolume() => _sets.Sum(s => s.Weight * s.Repetitions);
    }

}
