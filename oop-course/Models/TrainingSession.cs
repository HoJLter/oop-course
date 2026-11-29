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

        public TrainingResult? Result { get; private set; }

        public TrainingSession(Exercise ex)
        {
            Ex = ex;
        }

        public void Start()
        {
            if (Status != SessionStatus.Created)
            {
                throw new Exception("Тренировка уже была начата");
            }
            Status = SessionStatus.Running;
            StartedAt = DateTime.UtcNow;
        }

        public void Finish()
        {
            if (Status != SessionStatus.Running)
            {
                throw new InvalidOperationException("Тренировка должна быть запущена");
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
            );

            Status = SessionStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == SessionStatus.Cancelled ||
                Status == SessionStatus.Completed)
            {
                throw new Exception("Тренировка уже закончилась");
            }
            FinishedAt = DateTime.UtcNow;
            Status = SessionStatus.Cancelled;
        }

        public void UpdateInput(string input)
        {
            if (Status != SessionStatus.Running)
            {
                throw new Exception("Тренировка не запущена");
            }

            TypedText = input;
        }
    }
}
