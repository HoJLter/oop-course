using oop_course.Controllers;
using oop_course.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace oop_course.Forms
{
    public partial class TrainingForm : Form
    {
        private string _targetText = "";
        private string _typedText = "";

        private readonly TrainingController _controller;
        private Form _parent;

        public TrainingForm(Form parent, TrainingController controller)
        {
            InitializeComponent();

            _parent = parent;
            _controller = controller;

            var session = _controller.Session ?? throw new InvalidOperationException("Сессия не создана");

            _targetText = session.Ex.ExerciseText;

            typingBox.Text = _targetText;
            typingBox.ReadOnly = true;
            typingBox.ForeColor = Color.Gray;

            typingBox.KeyPress += typingBox_KeyPress;
            typingBox.KeyDown += typingBox_KeyDown;


            FormClosed += (_, _) =>
            {
                var session = _controller.Session;

                if (session?.Status == SessionStatus.Running ||
                    session?.Status == SessionStatus.Created)
                {
                    _controller.CancelTraining();
                }

                _parent.Show();
            };

        }
    
        private void UpdateTextColors()
        {
            typingBox.SelectAll();

            typingBox.SelectionColor = Color.Gray;

            for (int i = 0; i < _typedText.Length; i++)
            {
                typingBox.Select(i, 1);

                typingBox.SelectionColor = _typedText[i] == _targetText[i]? Color.Green: Color.Red;
            }

            typingBox.Select(_typedText.Length, 0);
        }

        private void typingBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;

            if (char.IsControl(e.KeyChar)) {
                return;
            }

            if (_typedText.Length >= _targetText.Length)
            {
                return;
            }

            _typedText += e.KeyChar;

            _controller.UpdateInput(_typedText);

            UpdateTextColors();
        }

        private void typingBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                if (_typedText.Length > 0)
                {
                    _typedText = _typedText.Remove(_typedText.Length - 1);

                    _controller.UpdateInput(_typedText);
                    UpdateTextColors();
                }

                e.SuppressKeyPress = true;
            }
        }
    }
}
