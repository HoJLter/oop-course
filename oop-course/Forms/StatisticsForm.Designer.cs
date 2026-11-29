namespace oop_course.Forms
{
    partial class StatisticsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            bestSpeed = new Label();
            midSpeed = new Label();
            label9 = new Label();
            trainingsCount = new Label();
            label1 = new Label();
            label2 = new Label();
            midAccuracy = new Label();
            label10 = new Label();
            historyStatisticsTable = new TableLayoutPanel();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            titleLabel = new Label();
            panel1 = new Panel();
            backButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            historyStatisticsTable.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(historyStatisticsTable, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 47);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(800, 357);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel2, 2);
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.Controls.Add(bestSpeed, 3, 1);
            tableLayoutPanel2.Controls.Add(midSpeed, 3, 0);
            tableLayoutPanel2.Controls.Add(label9, 2, 0);
            tableLayoutPanel2.Controls.Add(trainingsCount, 1, 0);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 0, 1);
            tableLayoutPanel2.Controls.Add(midAccuracy, 1, 1);
            tableLayoutPanel2.Controls.Add(label10, 2, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(5, 5);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.Size = new Size(790, 169);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // bestSpeed
            // 
            bestSpeed.Dock = DockStyle.Fill;
            bestSpeed.Location = new Point(518, 85);
            bestSpeed.Name = "bestSpeed";
            bestSpeed.Size = new Size(267, 82);
            bestSpeed.TabIndex = 13;
            bestSpeed.Text = "label14";
            bestSpeed.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // midSpeed
            // 
            midSpeed.Dock = DockStyle.Fill;
            midSpeed.Location = new Point(518, 2);
            midSpeed.Name = "midSpeed";
            midSpeed.Size = new Size(267, 81);
            midSpeed.TabIndex = 12;
            midSpeed.Text = "label13";
            midSpeed.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.Dock = DockStyle.Fill;
            label9.Location = new Point(399, 2);
            label9.Name = "label9";
            label9.Size = new Size(111, 81);
            label9.TabIndex = 8;
            label9.Text = "Средняя скорость";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // trainingsCount
            // 
            trainingsCount.Dock = DockStyle.Fill;
            trainingsCount.Location = new Point(124, 2);
            trainingsCount.Name = "trainingsCount";
            trainingsCount.Size = new Size(267, 81);
            trainingsCount.TabIndex = 4;
            trainingsCount.Text = "label5";
            trainingsCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(5, 2);
            label1.Name = "label1";
            label1.Size = new Size(111, 81);
            label1.TabIndex = 0;
            label1.Text = "Всего тренировок";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(5, 85);
            label2.Name = "label2";
            label2.Size = new Size(111, 82);
            label2.TabIndex = 1;
            label2.Text = "Средняя точность";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // midAccuracy
            // 
            midAccuracy.Dock = DockStyle.Fill;
            midAccuracy.Location = new Point(124, 85);
            midAccuracy.Name = "midAccuracy";
            midAccuracy.Size = new Size(267, 82);
            midAccuracy.TabIndex = 5;
            midAccuracy.Text = "label6";
            midAccuracy.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.Dock = DockStyle.Fill;
            label10.Location = new Point(399, 85);
            label10.Name = "label10";
            label10.Size = new Size(111, 82);
            label10.TabIndex = 9;
            label10.Text = "Лучшая скорость";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // historyStatisticsTable
            // 
            historyStatisticsTable.AutoScroll = true;
            historyStatisticsTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            historyStatisticsTable.ColumnCount = 4;
            tableLayoutPanel1.SetColumnSpan(historyStatisticsTable, 2);
            historyStatisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            historyStatisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            historyStatisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            historyStatisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            historyStatisticsTable.Controls.Add(label6, 3, 0);
            historyStatisticsTable.Controls.Add(label5, 2, 0);
            historyStatisticsTable.Controls.Add(label4, 1, 0);
            historyStatisticsTable.Controls.Add(label3, 0, 0);
            historyStatisticsTable.Dock = DockStyle.Fill;
            historyStatisticsTable.Location = new Point(2, 179);
            historyStatisticsTable.Margin = new Padding(0);
            historyStatisticsTable.Name = "historyStatisticsTable";
            historyStatisticsTable.RowCount = 2;
            historyStatisticsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            historyStatisticsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            historyStatisticsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            historyStatisticsTable.Size = new Size(796, 176);
            historyStatisticsTable.TabIndex = 1;
            historyStatisticsTable.Padding = new Padding(0, 0, SystemInformation.VerticalScrollBarWidth, 0);

            // 
            // label6
            // 
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(599, 2);
            label6.Name = "label6";
            label6.Size = new Size(192, 35);
            label6.TabIndex = 3;
            label6.Text = "Точность";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(401, 2);
            label5.Name = "label5";
            label5.Size = new Size(190, 35);
            label5.TabIndex = 2;
            label5.Text = "Скорость";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(203, 2);
            label4.Name = "label4";
            label4.Size = new Size(190, 35);
            label4.TabIndex = 1;
            label4.Text = "Упражнение";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(5, 2);
            label3.Name = "label3";
            label3.Size = new Size(190, 35);
            label3.TabIndex = 0;
            label3.Text = "Дата";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // titleLabel
            // 
            titleLabel.BorderStyle = BorderStyle.Fixed3D;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 16F);
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 47);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Статистика";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(backButton);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 404);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 46);
            panel1.TabIndex = 2;
            // 
            // backButton
            // 
            backButton.Location = new Point(654, 6);
            backButton.Name = "backButton";
            backButton.Size = new Size(124, 29);
            backButton.TabIndex = 0;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // StatisticsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(titleLabel);
            Controls.Add(panel1);
            Name = "StatisticsForm";
            Text = "Statistics";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            historyStatisticsTable.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label titleLabel;
        private TableLayoutPanel tableLayoutPanel2;
        private Label bestSpeed;
        private Label midSpeed;
        private Label label9;
        private Label trainingsCount;
        private Label label1;
        private Label label2;
        private Label midAccuracy;
        private Label label10;
        private TableLayoutPanel historyStatisticsTable;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label6;
        private Panel panel1;
        private Button backButton;
    }
}