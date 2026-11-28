using oop_course.Controllers;
using oop_course.Forms;
using oop_course.Repositories;

namespace oop_course
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private ExerciseRepository exerciseRepository = new ExerciseRepository();

        private readonly MainController _mainController;
        private readonly CatalogController _catalogController;
        private readonly TrainingController _trainingController;

        public MainForm(MainController mainController,
             CatalogController catalogController,
            TrainingController trainingController)
        {
            InitializeComponent();

            _mainController = mainController;
            _catalogController = catalogController;
            _trainingController = trainingController;
        }


        private void trainingButton_Click(object sender, EventArgs e)
        {
            var catalogForm = new CatalogForm(this, _catalogController);

            catalogForm.TrainingRequested += exerciseId =>
            {
                _mainController.StartTraining(exerciseId);

                var trainingForm = new TrainingForm(
                    catalogForm,
                    _trainingController
                );

                catalogForm.Hide();
                trainingForm.Show();
            };

            Hide();
            catalogForm.Show();
        }
    }
}
