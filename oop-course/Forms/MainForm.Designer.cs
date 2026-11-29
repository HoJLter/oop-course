namespace oop_course
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            statisticsButton = new Button();
            trainingButton = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(400, 37);
            label1.TabIndex = 0;
            label1.Text = "Тренажер скоропечатания";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // statisticsButton
            // 
            statisticsButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statisticsButton.Location = new Point(3, 75);
            statisticsButton.Name = "statisticsButton";
            statisticsButton.Size = new Size(244, 29);
            statisticsButton.TabIndex = 0;
            statisticsButton.Text = "Статистика";
            statisticsButton.UseVisualStyleBackColor = true;
            statisticsButton.Click += statisticsButton_Click;
            // 
            // trainingButton
            // 
            trainingButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trainingButton.Location = new Point(3, 3);
            trainingButton.Name = "trainingButton";
            trainingButton.Size = new Size(244, 29);
            trainingButton.TabIndex = 1;
            trainingButton.Text = "Тренировка";
            trainingButton.UseVisualStyleBackColor = true;
            trainingButton.Click += trainingButton_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(statisticsButton, 0, 2);
            tableLayoutPanel1.Controls.Add(trainingButton, 0, 0);
            tableLayoutPanel1.Location = new Point(70, 47);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(250, 111);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(177, 114);
            panel1.Name = "panel1";
            panel1.Size = new Size(404, 213);
            panel1.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "MainForm";
            Text = "Menu";
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button statisticsButton;
        private Button trainingButton;
        private Panel panel1;
    }
}
