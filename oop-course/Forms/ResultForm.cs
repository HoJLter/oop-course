using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using oop_course.Models;

namespace oop_course.Forms
{
    public partial class ResultForm : Form
    {
        private readonly TrainingResult _result;

        public ResultForm(TrainingResult result)
        {
            InitializeComponent();

            _result = result;

            continueButton.Click += continueButton_Click;
        }

        private void ResultForm_Load(object sender, EventArgs e)
        {
            durationValue.Text = _result.Duration.ToString(@"hh\:mm\:ss");
            speedValue.Text = $"{_result.Speed:F1} симв/мин";
            accuracyValue.Text = $"{_result.Accuracy:F1}%";
            errorCountValue.Text = _result.ErrorsCount.ToString();
        }

        private void continueButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void gridLayout_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}

