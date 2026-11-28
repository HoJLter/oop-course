namespace oop_course.Forms
{
    partial class ResultForm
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
            gridLayout = new TableLayoutPanel();
            errorCountValue = new Label();
            accuracyValue = new Label();
            speedValue = new Label();
            durationValue = new Label();
            durationLabel = new Label();
            speedLabel = new Label();
            accuracyLabel = new Label();
            errorsCountLabel = new Label();
            titleLabel = new Label();
            continueButton = new Button();
            gridLayout.SuspendLayout();
            SuspendLayout();
            // 
            // gridLayout
            // 
            gridLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetDouble;
            gridLayout.ColumnCount = 2;
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            gridLayout.Controls.Add(errorCountValue, 1, 3);
            gridLayout.Controls.Add(accuracyValue, 1, 2);
            gridLayout.Controls.Add(speedValue, 1, 1);
            gridLayout.Controls.Add(durationValue, 1, 0);
            gridLayout.Controls.Add(durationLabel, 0, 0);
            gridLayout.Controls.Add(speedLabel, 0, 1);
            gridLayout.Controls.Add(accuracyLabel, 0, 2);
            gridLayout.Controls.Add(errorsCountLabel, 0, 3);
            gridLayout.Location = new Point(175, 116);
            gridLayout.Name = "gridLayout";
            gridLayout.RowCount = 4;
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            gridLayout.Size = new Size(379, 204);
            gridLayout.TabIndex = 0;
            gridLayout.Paint += gridLayout_Paint;
            // 
            // errorCountValue
            // 
            errorCountValue.Dock = DockStyle.Fill;
            errorCountValue.Location = new Point(194, 153);
            errorCountValue.Name = "errorCountValue";
            errorCountValue.Size = new Size(179, 48);
            errorCountValue.TabIndex = 8;
            errorCountValue.Text = "label9";
            errorCountValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // accuracyValue
            // 
            accuracyValue.Dock = DockStyle.Fill;
            accuracyValue.Location = new Point(194, 103);
            accuracyValue.Name = "accuracyValue";
            accuracyValue.Size = new Size(179, 47);
            accuracyValue.TabIndex = 7;
            accuracyValue.Text = "label8";
            accuracyValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // speedValue
            // 
            speedValue.Dock = DockStyle.Fill;
            speedValue.Location = new Point(194, 53);
            speedValue.Name = "speedValue";
            speedValue.Size = new Size(179, 47);
            speedValue.TabIndex = 6;
            speedValue.Text = "label7";
            speedValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // durationValue
            // 
            durationValue.Dock = DockStyle.Fill;
            durationValue.Location = new Point(194, 3);
            durationValue.Name = "durationValue";
            durationValue.Size = new Size(179, 47);
            durationValue.TabIndex = 5;
            durationValue.Text = "label6";
            durationValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // durationLabel
            // 
            durationLabel.Dock = DockStyle.Fill;
            durationLabel.Location = new Point(6, 3);
            durationLabel.Name = "durationLabel";
            durationLabel.Size = new Size(179, 47);
            durationLabel.TabIndex = 0;
            durationLabel.Text = "Время";
            durationLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // speedLabel
            // 
            speedLabel.Dock = DockStyle.Fill;
            speedLabel.Location = new Point(6, 53);
            speedLabel.Name = "speedLabel";
            speedLabel.Size = new Size(179, 47);
            speedLabel.TabIndex = 1;
            speedLabel.Text = "Скорость";
            speedLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // accuracyLabel
            // 
            accuracyLabel.Dock = DockStyle.Fill;
            accuracyLabel.Location = new Point(6, 103);
            accuracyLabel.Name = "accuracyLabel";
            accuracyLabel.Size = new Size(179, 47);
            accuracyLabel.TabIndex = 2;
            accuracyLabel.Text = "Точность";
            accuracyLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // errorsCountLabel
            // 
            errorsCountLabel.Dock = DockStyle.Fill;
            errorsCountLabel.Location = new Point(6, 153);
            errorsCountLabel.Name = "errorsCountLabel";
            errorsCountLabel.Size = new Size(179, 48);
            errorsCountLabel.TabIndex = 3;
            errorsCountLabel.Text = "Количество ошибок";
            errorsCountLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F);
            titleLabel.Location = new Point(292, 58);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(154, 37);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Результаты";
            // 
            // continueButton
            // 
            continueButton.Location = new Point(292, 345);
            continueButton.Name = "continueButton";
            continueButton.Size = new Size(154, 29);
            continueButton.TabIndex = 2;
            continueButton.Text = "Продолжить";
            continueButton.UseVisualStyleBackColor = true;
            // 
            // ResultForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(continueButton);
            Controls.Add(titleLabel);
            Controls.Add(gridLayout);
            Name = "ResultForm";
            Text = "ResultForm";
            Load += ResultForm_Load;
            gridLayout.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel gridLayout;
        private Label durationLabel;
        private Label errorCountValue;
        private Label accuracyValue;
        private Label speedValue;
        private Label durationValue;
        private Label speedLabel;
        private Label accuracyLabel;
        private Label errorsCountLabel;
        private Label titleLabel;
        private Button continueButton;
    }
}