
using oop_course.Controllers;
using oop_course.Models;

namespace oop_course.Forms
{
    public partial class TrainingForm : Form
    {
        private string _targetText = "";
        private string _typedText = "";

        private readonly TrainingController _controller;
        private readonly StatisticsController _statisticsController;

        private readonly Form _parent;

        public TrainingForm(Form parent, TrainingController controller, StatisticsController statisticsController)
        {
            InitializeComponent();

            _parent = parent;
            _controller = controller;
            _statisticsController = statisticsController;

            var session = _controller.Session
                ?? throw new InvalidOperationException("Сессия не создана");

            _targetText = session.Ex.ExerciseText;

            titleLabel.Text = session.Ex.Title;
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

                var currentSession = _controller.Session;

                if (currentSession?.Status == SessionStatus.Running ||
                    currentSession?.Status == SessionStatus.Created)
                {
                    _controller.CancelTraining();
                }

                _parent.Show();
            };
        }

        private void trainingTimer_Tick(object? sender, EventArgs e)
        {
            var session = _controller.Session;

            if (session?.Status != SessionStatus.Running ||
                session.StartedAt == null)
            {
                return;
            }

            TimeSpan elapsed = DateTime.UtcNow - session.StartedAt.Value;

            timeLabel.Text = elapsed.ToString(@"mm\:ss");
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

            if (_typedText.Length >= _targetText.Length)
                return;

            int index = _typedText.Length;

            _typedText += e.KeyChar;

            _controller.UpdateInput(_typedText);

            if (!trainingTimer.Enabled)
            {
                trainingTimer.Start();
            }

            Color color = e.KeyChar == _targetText[index]
                ? Color.Green
                : Color.Red;

            UpdateCharColor(index, color);

            if (_typedText.Length == _targetText.Length)
            {
                FinishTraining();
            }
        }

        private void typingBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                if (_typedText.Length > 0)
                {
                    int index = _typedText.Length - 1;

                    _typedText = _typedText.Remove(index);

                    _controller.UpdateInput(_typedText);

                    UpdateCharColor(index, Color.Gray);
                }

                e.SuppressKeyPress = true;
            }
        }

        private void FinishTraining()
        {
            _controller.FinishTraining();

            trainingTimer.Stop();

            var session = _controller.Session ?? throw new InvalidOperationException("Сессия отсутствует");

            if (session.StartedAt.HasValue && session.FinishedAt.HasValue)
            {
                TimeSpan elapsed =
                    session.FinishedAt.Value - session.StartedAt.Value;

                timeLabel.Text = elapsed.ToString(@"mm\:ss");
            }

            var result = session.Result ?? throw new InvalidOperationException("Результат отсутствует");

            _statisticsController.SaveResult(result);

            using var resultForm = new ResultForm(result);

            resultForm.ShowDialog(this);

            Close();
        }
    }
}
