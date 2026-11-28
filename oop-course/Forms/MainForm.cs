using oop_course.Forms;
using oop_course.Repositories;

namespace oop_course
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private ExerciseRepository exerciseRepository = new ExerciseRepository();
        public MainForm()
        {
            InitializeComponent();
            trainingButton.Click += trainingButton_Click;
        }

        private void trainingButton_Click(object? sender, EventArgs e)
        {
            CatalogForm form = new CatalogForm();
            this.Hide();
        }
    }
}
