using oop_course.Models;
using oop_course.Repositories;

namespace oop_course.Controllers
{
    public class StatisticsController
    {
        private readonly StatisticsRepository _repository;

        public StatisticsController(StatisticsRepository repository)
        {
            _repository = repository;
        }

        public void SaveResult(TrainingResult result)
        {
            _repository.Add(result);
        }

        public List<TrainingResult> GetHistory()
        {
            return _repository.GetAll();
        }

        public int GetTrainingsCount() => GetHistory().Count;

        public double GetAverageSpeed() => GetStatistics().AverageSpeed;

        public double GetAverageAccuracy() => GetStatistics().AverageAccuracy;

        public double GetBestSpeed() => GetStatistics().BestSpeed;

        public (List<TrainingResult> History, double AverageAccuracy, double AverageSpeed, double BestSpeed)
            GetStatistics()
        {
            var history = GetHistory();
            if (history.Count == 0)
                return (history, 0, 0, 0);

            return (history, history.Average(result => result.Accuracy),
                history.Average(result => result.Speed), history.Max(result => result.Speed));
        }
    }
}
