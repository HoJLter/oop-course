using oop_course.Models;

namespace oop_course.Controllers
{
    public class TrainingController
    {
        private readonly StatisticsController _statisticsController;

        public TrainingSession? Session { get; private set; }

        public TrainingController(StatisticsController statisticsController)
        {
            _statisticsController = statisticsController;
        }

        public void CreateSession(Exercise ex)
        {
            if (Session?.Status is SessionStatus.Created or SessionStatus.Running)
                throw new InvalidOperationException("Текущая тренировка ещё не закончена");

            Session = new TrainingSession(ex);
        }

        public TrainingResult? UpdateInput(string input)
        {
            var session = Session ?? throw new InvalidOperationException("Сессия не создана");

            // Повтор того же ввода после ошибки записи сохраняет уже рассчитанный результат.
            if (session.Status == SessionStatus.Completed && input == session.TypedText)
                return FinishTraining();

            session.UpdateInput(input);
            return session.CanFinish ? FinishTraining() : null;
        }

        public TrainingResult FinishTraining()
        {
            var session = Session ?? throw new InvalidOperationException("Сессия не создана");

            if (session.Status != SessionStatus.Completed)
                session.Finish();

            var result = session.Result!;
            _statisticsController.SaveResult(result);
            return result;
        }

        public void CancelTraining()
        {
            if (Session?.Status is SessionStatus.Created or SessionStatus.Running)
                Session.Cancel();
        }
    }
}
