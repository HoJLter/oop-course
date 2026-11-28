using oop_course.Controllers;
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
        private Form _parent;
        private ExerciseRepository _exRepo;
        private CatalogController controller;

        public CatalogForm(Form parent)
        {
            InitializeComponent();

            _parent = parent;
            this.FormClosed += (sender, e) => parent.Show();

            _exRepo = new ExerciseRepository();
            controller = new CatalogController(_exRepo);

            var excersices = controller.GetExerciseList();

            exListBox.DataSource = excersices;
            exListBox.DisplayMember = "Title";

            var rowNames = new List<string>()
            {
                "Номер упражнения",
                "Название",
                "Сложность",
                "Текст"
            };
            var rowValues = new List<string>()
            {
                
            };


            int rowNum = 0;
            foreach (string name in rowNames)
            {
                var label = new Label();
                label.Text = name;
                exInfoTable.Controls.Add(label, 0, rowNum);
                rowNum++;
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            _parent.Show();
            this.Close();
        }

        
    }
}
