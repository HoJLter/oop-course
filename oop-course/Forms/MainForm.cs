using oop_course.Controllers;
using oop_course.Forms;

namespace oop_course
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private readonly MainController _mainController;

        public MainForm(MainController mainController)
        {
            InitializeComponent();
            _mainController = mainController;
        }

        private void trainingButton_Click(object sender, EventArgs e)
        {
            var exercises = _mainController.GetExerciseList();
            var catalogForm = new CatalogForm(this, exercises);

            catalogForm.TrainingRequested += exerciseId =>
            {
                var exercise = _mainController.StartTraining(exerciseId);
                var trainingForm = new TrainingForm(catalogForm, _mainController, exercise);

                catalogForm.Hide();
                trainingForm.Show();
            };

            Hide();
            catalogForm.Show();
        }

        private void statisticsButton_Click(object sender, EventArgs e)
        {
            var (history, averageAccuracy, averageSpeed, bestSpeed) = _mainController.GetStatistics();
            using var statisticsForm = new StatisticsForm(history, averageAccuracy, averageSpeed, bestSpeed);
            statisticsForm.ShowDialog(this);
        }
    }
}
