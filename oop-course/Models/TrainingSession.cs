using System;
using System.Collections.Generic;
using System.Text;

namespace oop_course.Models
{
    public enum SessionStatus
    {
        Created,
        Running,
        Completed,
        Cancelled
    }


    public class TrainingSession
    {
        public Exercise Ex { get; }

        public DateTime? StartedAt { get; private set; }
        public DateTime? FinishedAt { get; private set; }

        public string TypedText { get; private set; } = "";

        public SessionStatus Status { get; private set; } = SessionStatus.Created;

        public bool CanFinish => Status == SessionStatus.Running &&
            TypedText.Length == Ex.ExerciseText.Length;

        public TrainingResult? Result { get; private set; }

        public TrainingSession(Exercise ex)
        {
            ArgumentNullException.ThrowIfNull(ex);
            if (string.IsNullOrEmpty(ex.ExerciseText))
                throw new ArgumentException("Текст упражнения пуст", nameof(ex));

            Ex = ex;
        }

        public void Start()
        {
            if (Status != SessionStatus.Created)
            {
                throw new InvalidOperationException("Тренировка уже была начата");
            }
            Status = SessionStatus.Running;
            StartedAt = DateTime.UtcNow;
        }

        public void Finish()
        {
            if (!CanFinish)
            {
                throw new InvalidOperationException("Для завершения тренировки нужно набрать весь текст");
            }

            FinishedAt = DateTime.UtcNow;

            int errors = 0;

            for (int i = 0; i < TypedText.Length; i++)
            {
                if (TypedText[i] != Ex.ExerciseText[i])
                {
                    errors++;
                }
            }

            Result = new TrainingResult(
                Ex.Id,
                Ex.Title,
                FinishedAt.Value,
                FinishedAt.Value - StartedAt!.Value,
                TypedText.Length,
                errors
            ) { Id = Guid.NewGuid() };

            Status = SessionStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == SessionStatus.Cancelled ||
                Status == SessionStatus.Completed)
            {
                throw new InvalidOperationException("Тренировка уже закончилась");
            }
            FinishedAt = DateTime.UtcNow;
            Status = SessionStatus.Cancelled;
        }

        public void UpdateInput(string input)
        {
            ArgumentNullException.ThrowIfNull(input);
            if (Status is not (SessionStatus.Created or SessionStatus.Running))
                throw new InvalidOperationException("Тренировка уже закончилась");
            if (input.Length > Ex.ExerciseText.Length)
                throw new ArgumentException("Ввод длиннее текста упражнения", nameof(input));

            if (Status == SessionStatus.Created)
            {
                if (input.Length == 0)
                    return;

                Start();
            }

            TypedText = input;
        }
    }
}
