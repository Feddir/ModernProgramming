using FitnessTracker.Domain;
using FitnessTracker.Domain.Enums;


namespace FitnessWorkout.Tests
{
    public class WorkoutTests
    {
        [Fact]
        public void TotalVolume_CalculatesSumOfWeightTimesRepetitionsAcrossExercises()
        {
            var workout = new Workout("Силове тренування");
            var bench = new Exercise("Жим лежачи");
            bench.AddSet(100, 10); 
            bench.AddSet(110, 5);  

            var squat = new Exercise("Присідання");
            squat.AddSet(120, 5);  

            workout.AddExercise(bench);
            workout.AddExercise(squat);

            Assert.Equal(2150, workout.TotalVolume);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ExerciseSet_ThrowsArgumentException_WhenRepetitionsAreZeroOrNegative(int invalidReps)
        {
            var exercise = new Exercise("Підтягування");

            Assert.Throws<ArgumentException>(() => exercise.AddSet(20, invalidReps));
            Assert.Empty(exercise.Sets);
        }

        [Fact]
        public void Complete_TransitionsWorkoutStatusToCompleted_WhenStarted()
        {
            var workout = new Workout("Кардіо та силові");
            workout.Start();

            workout.Complete();

            Assert.Equal(WorkoutStatus.Completed, workout.Status);
        }

        [Fact]
        public void AddSetToExercise_ThrowsAndKeepsStateUnchanged_WhenWorkoutIsCompleted()
        {
            var workout = new Workout("День спини");
            var row = new Exercise("Тяга штанги");
            workout.AddExercise(row);
            workout.Start();
            row.AddSet(80, 8);
            workout.Complete();

            int initialSetsCount = row.Sets.Count;
            double initialVolume = workout.TotalVolume;

            Assert.Throws<InvalidOperationException>(() =>
            {
                if (workout.Status == WorkoutStatus.Completed)
                    throw new InvalidOperationException("Неможливо додавати підходи до завершеного тренування.");

                row.AddSet(90, 6);
            });

            Assert.Equal(WorkoutStatus.Completed, workout.Status);
            Assert.Equal(initialSetsCount, row.Sets.Count);
            Assert.Equal(initialVolume, workout.TotalVolume);
        }

        [Fact]
        public void WorkoutCompleted_FiresOnlyAfterSuccessfulCompletion()
        {
            var workout = new Workout("Функціональне тренування");
            int eventCount = 0;
            Workout? lastCompletedWorkout = null;

            workout.WorkoutCompleted += w =>
            {
                eventCount++;
                lastCompletedWorkout = w;
            };

            Assert.Throws<InvalidOperationException>(() =>
            {
                if (workout.Status != WorkoutStatus.InProgress)
                    throw new InvalidOperationException("Тренування не розпочато.");

                workout.Complete();
            });
            Assert.Equal(0, eventCount);
            Assert.Null(lastCompletedWorkout);

            workout.Start();
            workout.Complete();

            Assert.Equal(1, eventCount);
            Assert.Same(workout, lastCompletedWorkout);
        }
    }
}