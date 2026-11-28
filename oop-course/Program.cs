using oop_course.Controllers;
using oop_course.Repositories;

namespace oop_course
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var exerciseRepository = new ExerciseRepository();

            var catalogController = new CatalogController(exerciseRepository);
            var trainingController = new TrainingController();

            var mainController = new MainController(
                catalogController,
                trainingController
            );


            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm(
                mainController,
                catalogController,
                trainingController));
        }
    }
}