using oop_course.Controllers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace oop_course.Forms
{
    public partial class StatisticsForm : Form
    {
        private StatisticsController _controller;

        public StatisticsForm(StatisticsController controller)
        {
            InitializeComponent();
            _controller = controller;

            historyStatisticsTable.AutoScroll = true;
            historyStatisticsTable.AutoSize = false;

            LoadStatistics();
            LoadHistory();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadHistory()
        {
            var results = _controller.GetHistory()
                .OrderByDescending(r => r.CompletedAt)
                .ToList();

            historyStatisticsTable.SuspendLayout();

            for (int i = historyStatisticsTable.Controls.Count - 1; i >= 0; i--)
            {
                Control control = historyStatisticsTable.Controls[i];

                if (historyStatisticsTable.GetRow(control) > 0)
                {
                    historyStatisticsTable.Controls.RemoveAt(i);
                    control.Dispose();
                }
            }

            historyStatisticsTable.RowStyles.Clear();
            historyStatisticsTable.RowCount = 1;

            historyStatisticsTable.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30));

            int rowsCount = Math.Max(results.Count, 4);

            for (int i = 0; i < rowsCount; i++)
            {
                int row = historyStatisticsTable.RowCount++;

                historyStatisticsTable.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 35));

                if (i >= results.Count)
                    continue;

                var result = results[i];

                AddCell(result.CompletedAt.ToLocalTime().ToString("dd.MM.yyyy"), 0, row);
                AddCell(result.ExerciseTitle, 1, row);
                AddCell($"{result.Speed:F1}", 2, row);
                AddCell($"{result.Accuracy:F1}%", 3, row);
            }

            historyStatisticsTable.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            foreach (var result in results)
            {
                int row = historyStatisticsTable.RowCount++;

                historyStatisticsTable.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 35));

                AddCell(result.CompletedAt.ToLocalTime().ToString("dd.MM.yyyy"), 0, row);
                AddCell(result.ExerciseTitle, 1, row);
                AddCell($"{result.Speed:F1}", 2, row);
                AddCell($"{result.Accuracy:F1}%", 3, row);
            }

            historyStatisticsTable.ResumeLayout(true);
        }

        private void AddCell(string text, int column, int row)
        {
            historyStatisticsTable.Controls.Add(new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = Padding.Empty,
                AutoSize = false
            }, column, row);
        }

        private void LoadStatistics()
        {
            trainingsCount.Text = _controller.GetTrainingsCount().ToString();
            midAccuracy.Text = $"{_controller.GetAverageAccuracy():F1}%";
            midSpeed.Text = $"{_controller.GetAverageSpeed():F1} симв/мин";
            bestSpeed.Text = $"{_controller.GetBestSpeed():F1} симв/мин";
        }
    }
}