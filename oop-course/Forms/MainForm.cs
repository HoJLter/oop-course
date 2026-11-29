using oop_course.Controllers;
using oop_course.Forms;
using oop_course.Repositories;

namespace oop_course
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private readonly MainController _mainController;
        private readonly CatalogController _catalogController;
        private readonly TrainingController _trainingController;
        private readonly StatisticsController _statisticsController;

        public MainForm(MainController mainController,
             CatalogController catalogController,
            TrainingController trainingController,
            StatisticsController statisticsController)
        {
            InitializeComponent();

            _mainController = mainController;
            _catalogController = catalogController;
            _trainingController = trainingController;
            _statisticsController = statisticsController;
        }


        private void trainingButton_Click(object sender, EventArgs e)
        {
            var catalogForm = new CatalogForm(this, _catalogController);

            catalogForm.TrainingRequested += exerciseId =>
            {
                _mainController.StartTraining(exerciseId);

                var trainingForm = new TrainingForm(
                    catalogForm,
                    _trainingController,
                    _statisticsController
                );

                catalogForm.Hide();
                trainingForm.Show();
            };

            Hide();
            catalogForm.Show();
        }

        private void statisticsButton_Click(object sender, EventArgs e)
        {
            var statisticsForm = new StatisticsForm(_statisticsController);
            statisticsForm.ShowDialog();
        }
    }
}
