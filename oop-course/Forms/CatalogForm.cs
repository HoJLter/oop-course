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
        public CatalogForm()
        {
            InitializeComponent();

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
                var label = new Label();
                label.Text = name;
                exInfoTable.Controls.Add(label, 0, rowNum);
                rowNum++;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
