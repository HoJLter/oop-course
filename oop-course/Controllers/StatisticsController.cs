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

        public int GetTrainingsCount()
        {
            return _repository.GetAll().Count;
        }

        public double GetAverageSpeed()
        {
            var results = _repository.GetAll();

            return results.Count == 0
                ? 0
                : results.Average(r => r.Speed);
        }

        public double GetAverageAccuracy()
        {
            var results = _repository.GetAll();

            return results.Count == 0
                ? 0
                : results.Average(r => r.Accuracy);
        }

        public double GetBestSpeed()
        {
            var results = _repository.GetAll();

            return results.Count == 0
                ? 0
                : results.Max(r => r.Speed);
        }
    }
}