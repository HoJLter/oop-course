using System.Text.Json;
using oop_course.Controllers;
using oop_course.Models;

namespace oop_course.Forms
{
    public partial class TrainingForm : Form
    {
        private readonly string _targetText;
        private string _typedText = "";

        private readonly MainController _controller;

        public TrainingForm(Form parent, MainController controller, Exercise exercise)
        {
            InitializeComponent();

            _controller = controller;
            _targetText = exercise.ExerciseText;

            titleLabel.Text = exercise.Title;
            timeLabel.Text = "00:00";

            typingBox.Text = _targetText;
            typingBox.ReadOnly = true;
            typingBox.ForeColor = Color.Gray;

            typingBox.KeyPress += typingBox_KeyPress;
            typingBox.KeyDown += typingBox_KeyDown;

            trainingTimer.Interval = 100;
            trainingTimer.Tick += trainingTimer_Tick;

            FormClosed += (_, _) =>
            {
                trainingTimer.Stop();
                _controller.CancelTraining();
                parent.Show();
            };
        }

        private void trainingTimer_Tick(object? sender, EventArgs e)
        {
            if (_controller.TrainingStartedAt is DateTime startedAt)
                timeLabel.Text = (DateTime.UtcNow - startedAt).ToString(@"mm\:ss");
        }

        private void UpdateCharColor(int index, Color color)
        {
            typingBox.Select(index, 1);
            typingBox.SelectionColor = color;

            typingBox.Select(_typedText.Length, 0);
        }

        private void typingBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            e.Handled = true;

            if (char.IsControl(e.KeyChar))
                return;

            int index = _typedText.Length;
            string input = _typedText + e.KeyChar;
            TrainingResult? result;

            while (true)
            {
                try
                {
                    result = _controller.UpdateTrainingInput(input);
                    break;
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
                {
                    trainingTimer.Stop();
                    var choice = MessageBox.Show(this,
                        $"Не удалось сохранить результат.\n{error.Message}",
                        "Сохранение результата", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    if (choice != DialogResult.Retry)
                    {
                        Close();
                        return;
                    }
                }
            }

            _typedText = input;
            Color color = e.KeyChar == _targetText[index] ? Color.Green : Color.Red;
            UpdateCharColor(index, color);

            if (result != null)
            {
                trainingTimer.Stop();
                timeLabel.Text = result.Duration.ToString(@"mm\:ss");
                using var resultForm = new ResultForm(result);
                resultForm.ShowDialog(this);
                Close();
            }
            else if (!trainingTimer.Enabled)
            {
                trainingTimer.Start();
            }
        }

        private void typingBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Back)
                return;

            e.SuppressKeyPress = true;
            if (_typedText.Length == 0)
                return;

            int index = _typedText.Length - 1;
            string input = _typedText.Remove(index);
            _controller.UpdateTrainingInput(input);
            _typedText = input;
            UpdateCharColor(index, Color.Gray);
        }
    }
}
