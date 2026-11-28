using oop_course.Controllers;
using oop_course.Forms;
using oop_course.Repositories;

namespace oop_course
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private ExerciseRepository exerciseRepository = new ExerciseRepository();
        private readonly CatalogController _catalogController;

        public MainForm(CatalogController catalogController)
        {
            InitializeComponent();

            _catalogController = catalogController;
        }

        private void trainingButton_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var catalogForm = new CatalogForm(this, _catalogController);
            catalogForm.Show();
        }
    }
}
