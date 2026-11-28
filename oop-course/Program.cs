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
            ExerciseRepository exRepo = new ExerciseRepository();

            CatalogController catalogController = new CatalogController(exRepo);


            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm(catalogController));
        }
    }
}