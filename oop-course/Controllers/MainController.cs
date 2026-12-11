using oop_course.Models;

namespace oop_course.Controllers
{
    public class MainController
    {
        private readonly CatalogController _catalogController;
        private readonly TrainingController _trainingController;

        private readonly StatisticsController _statisticsController;

        public MainController(
            CatalogController catalogController,
            TrainingController trainingController,
            StatisticsController statisticsController)
        {
            _catalogController = catalogController;
            _trainingController = trainingController;
            _statisticsController = statisticsController;
        }

        public Exercise StartTraining(int exerciseId)
        {
            var exercise = _catalogController.GetExerciseById(exerciseId);

            if (exercise == null)
                throw new InvalidOperationException("Упражнение не найдено");

            _trainingController.CreateSession(exercise);
            return exercise;
        }

        public List<Exercise> GetExerciseList()
        {
            return _catalogController.GetExerciseList();
        }

        public TrainingResult? UpdateTrainingInput(string input)
        {
            return _trainingController.UpdateInput(input);
        }

        public void CancelTraining()
        {
            _trainingController.CancelTraining();
        }

        public DateTime? TrainingStartedAt => _trainingController.Session?.StartedAt;

        public (List<TrainingResult> History, double AverageAccuracy, double AverageSpeed, double BestSpeed)
            GetStatistics()
        {
            return _statisticsController.GetStatistics();
        }
    }
}
