using System.Collections.Generic;

namespace FitnessTracker.Domain.Interface
{
    public interface IProgressReporter
    {
        void Report(string message);
    }

    public class ConsoleProgressReporter : IProgressReporter
    {
        public void Report(string message) => System.Console.WriteLine($"[Progress] {message}");
    }

    public class InMemoryProgressReporter : IProgressReporter
    {
        private readonly List<string> _messages = new();
        public IReadOnlyList<string> Messages => _messages.AsReadOnly();

        public void Report(string message) => _messages.Add(message);
    }
}