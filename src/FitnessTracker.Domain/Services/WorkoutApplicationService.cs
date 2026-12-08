using System;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Enums;
using FitnessTracker.Domain.Interface;
using Microsoft.Extensions.Logging;

namespace FitnessTracker.Domain.Services
{
    public class WorkoutApplicationService
    {
        private readonly IProgressReporter _progressReporter;
        private readonly ILogger<WorkoutApplicationService> _logger;

        public WorkoutApplicationService(
            IProgressReporter progressReporter,
            ILogger<WorkoutApplicationService> logger)
        {
            _progressReporter = progressReporter ?? throw new ArgumentNullException(nameof(progressReporter));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CompleteWorkout(Workout workout)
        {
            ArgumentNullException.ThrowIfNull(workout);

            _logger.LogInformation("Спроба завершити тренування '{Title}'. Поточний статус: {Status}.",
                workout.Title, workout.Status);

            if (workout.Status == WorkoutStatus.Completed)
            {
                _logger.LogWarning("Тренування '{Title}' уже завершено. Стан не змінено.", workout.Title);
                return false;
            }

            if (workout.Status != WorkoutStatus.InProgress)
            {
                _logger.LogWarning("Тренування '{Title}' не можна завершити зі статусу {Status}.",
                    workout.Title, workout.Status);
                return false;
            }

            workout.Complete();

            double volume = workout.TotalVolume;
            string summary = $"Тренування '{workout.Title}' завершено. Досягнутий обсяг: {volume} кг.";

            _progressReporter.Report(summary);
            _logger.LogInformation("Зафіксовано завершення тренування '{Title}' з обсягом {Volume} кг.",
                workout.Title, volume);

            return true;
        }
    }
}