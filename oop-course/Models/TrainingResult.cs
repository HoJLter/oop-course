using System;
using System.Collections.Generic;
using System.Text;

namespace oop_course.Models
{
    public class TrainingResult
    {
        public TimeSpan Duration { get; }
        public int CharactersCount { get; }
        public int ErrorsCount { get; }

        public double Speed => Duration.TotalMinutes > 0 ? CharactersCount / Duration.TotalMinutes : 0;

        public double Accuracy => CharactersCount > 0 ? (double)(CharactersCount - ErrorsCount) / CharactersCount * 100 : 100;

        public TrainingResult(
            TimeSpan duration,
            int charactersCount,
            int errorsCount)
        {
            Duration = duration;
            CharactersCount = charactersCount;
            ErrorsCount = errorsCount;
        }
    }
}
