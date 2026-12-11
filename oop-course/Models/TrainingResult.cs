namespace oop_course.Models
{
    public class TrainingResult
    {
        public Guid Id { get; init; }
        public int ExerciseId { get; }
        public string ExerciseTitle { get; }

        public DateTime CompletedAt { get; }
        public TimeSpan Duration { get; }
        public int CharactersCount { get; }
        public int ErrorsCount { get; }

        public double Speed => Duration.TotalMinutes > 0
            ? CharactersCount / Duration.TotalMinutes
            : 0;

        public double Accuracy => CharactersCount > 0
            ? (double)(CharactersCount - ErrorsCount) / CharactersCount * 100
            : 100;

        public TrainingResult(
            int exerciseId,
            string exerciseTitle,
            DateTime completedAt,
            TimeSpan duration,
            int charactersCount,
            int errorsCount)
        {
            ExerciseId = exerciseId;
            ExerciseTitle = exerciseTitle;
            CompletedAt = completedAt;
            Duration = duration;
            CharactersCount = charactersCount;
            ErrorsCount = errorsCount;
        }
    }
}