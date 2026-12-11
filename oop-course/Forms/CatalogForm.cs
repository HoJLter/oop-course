using oop_course.Controllers;
using oop_course.Models;
using oop_course.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace oop_course.Forms
{
    public partial class CatalogForm : Form
    {
        private List<Label> _valueLabels = new List<Label>();

        public event Action<int>? TrainingRequested;

        public CatalogForm(Form parent, List<Exercise> exercises)
        {
            InitializeComponent();

            this.FormClosed += (sender, e) => parent.Show();

            
            var rowNames = new List<string>()
            {
                "Номер упражнения",
                "Название",
                "Сложность",
                "Текст"
            };

            int rowNum = 0;
            foreach (string name in rowNames)
            {
                var label1 = new Label();
                var label2 = new Label();
                label2.AutoSize = true;

                label1.Text = name;
                exInfoTable.Controls.Add(label1, 0, rowNum);
                exInfoTable.Controls.Add(label2, 1, rowNum);
                _valueLabels.Add(label2);

                rowNum++;
            }

            startExButton.Click += startButton_Click;
            exListBox.SelectedIndexChanged += ExListBox_SelectedIndexChanged;

            exListBox.DisplayMember = nameof(Exercise.Title);
            exListBox.ValueMember = nameof(Exercise.Id);
            exListBox.DataSource = exercises;
            ExListBox_SelectedIndexChanged(this, EventArgs.Empty);

        }

        private void ExListBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (exListBox.SelectedItem is not Exercise ex)
            {
                return;
            }

            _valueLabels[0].Text = ex.Id.ToString();
            _valueLabels[1].Text = ex.Title;
            _valueLabels[2].Text = ex.Difficulty.ToString();
            _valueLabels[3].Text = ex.ExerciseText;

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void startButton_Click(object? sender, EventArgs e)
        {
            if (exListBox.SelectedItem is not Exercise ex)
                return;

            TrainingRequested?.Invoke(ex.Id);
        }

    }
}
