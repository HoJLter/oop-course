namespace oop_course.Forms
{
    partial class CatalogForm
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
            exListBox = new ListBox();
            panel1 = new Panel();
            exInfoTable = new TableLayoutPanel();
            exInfoLabel = new Label();
            controlPanel = new Panel();
            backButton = new Button();
            startExButton = new Button();
            panel1.SuspendLayout();
            controlPanel.SuspendLayout();
            SuspendLayout();
            // 
            // exListBox
            // 
            exListBox.Dock = DockStyle.Left;
            exListBox.FormattingEnabled = true;
            exListBox.Location = new Point(0, 0);
            exListBox.Name = "exListBox";
            exListBox.Size = new Size(168, 450);
            exListBox.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(exInfoTable);
            panel1.Controls.Add(exInfoLabel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(168, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(632, 385);
            panel1.TabIndex = 1;
            // 
            // exInfoTable
            // 
            exInfoTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetDouble;
            exInfoTable.ColumnCount = 2;
            exInfoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            exInfoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            exInfoTable.Dock = DockStyle.Fill;
            exInfoTable.Location = new Point(0, 25);
            exInfoTable.Name = "exInfoTable";
            exInfoTable.RowCount = 4;
            exInfoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            exInfoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            exInfoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            exInfoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            exInfoTable.Size = new Size(628, 356);
            exInfoTable.TabIndex = 1;
            // 
            // exInfoLabel
            // 
            exInfoLabel.BorderStyle = BorderStyle.Fixed3D;
            exInfoLabel.Dock = DockStyle.Top;
            exInfoLabel.Location = new Point(0, 0);
            exInfoLabel.Name = "exInfoLabel";
            exInfoLabel.Size = new Size(628, 25);
            exInfoLabel.TabIndex = 0;
            exInfoLabel.Text = "Информация об упражнении";
            // 
            // controlPanel
            // 
            controlPanel.BorderStyle = BorderStyle.Fixed3D;
            controlPanel.Controls.Add(backButton);
            controlPanel.Controls.Add(startExButton);
            controlPanel.Dock = DockStyle.Fill;
            controlPanel.Location = new Point(168, 385);
            controlPanel.Name = "controlPanel";
            controlPanel.Size = new Size(632, 65);
            controlPanel.TabIndex = 2;
            // 
            // backButton
            // 
            backButton.Location = new Point(329, 22);
            backButton.Name = "backButton";
            backButton.Size = new Size(141, 29);
            backButton.TabIndex = 1;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // startExButton
            // 
            startExButton.Location = new Point(476, 22);
            startExButton.Name = "startExButton";
            startExButton.Size = new Size(141, 29);
            startExButton.TabIndex = 0;
            startExButton.Text = "Выбрать";
            startExButton.UseVisualStyleBackColor = true;
            // 
            // CatalogForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(controlPanel);
            Controls.Add(panel1);
            Controls.Add(exListBox);
            Name = "CatalogForm";
            Text = "Materials";
            panel1.ResumeLayout(false);
            controlPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ListBox exListBox;
        private Panel panel1;
        private Label exInfoLabel;
        private Panel controlPanel;
        private TableLayoutPanel exInfoTable;
        private Button startExButton;
        private Button backButton;
    }
}