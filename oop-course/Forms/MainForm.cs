using oop_course.Forms;
using oop_course.Repositories;

namespace oop_course
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private ExerciseRepository exerciseRepository = new ExerciseRepository();
        CatalogForm catalogForm;

        public MainForm()
        {
            InitializeComponent();
        }

        private void trainingButton_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var catalogForm = new CatalogForm(this);
            catalogForm.Show();
        }
    }
}
