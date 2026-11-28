using oop_course.Models;

namespace oop_course.Controllers
{
    public class MainController
    {
        private readonly CatalogController _catalogController;
        private readonly TrainingController _trainingController;

        public MainController(
            CatalogController catalogController,
            TrainingController trainingController)
        {
            _catalogController = catalogController;
            _trainingController = trainingController;
        }

        public void StartTraining(int exerciseId)
        {
            var exercise = _catalogController.GetExerciseById(exerciseId);

            if (exercise == null)
                throw new InvalidOperationException("Упражнение не найдено");

            _trainingController.CreateSession(exercise);
        }
    }
}