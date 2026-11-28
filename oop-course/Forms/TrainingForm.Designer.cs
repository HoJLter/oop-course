namespace oop_course.Forms
{
    partial class TrainingForm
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
            components = new System.ComponentModel.Container();
            titleLabel = new Label();
            typingBox = new RichTextBox();
            timeLabel = new Label();
            trainingTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.BorderStyle = BorderStyle.Fixed3D;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 20F);
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 55);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Title";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // typingBox
            // 
            typingBox.ForeColor = Color.Silver;
            typingBox.Location = new Point(133, 140);
            typingBox.Name = "typingBox";
            typingBox.ShortcutsEnabled = false;
            typingBox.Size = new Size(531, 120);
            typingBox.TabIndex = 1;
            typingBox.Text = "";
            // 
            // timeLabel
            // 
            timeLabel.AutoSize = true;
            timeLabel.Location = new Point(374, 279);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(44, 20);
            timeLabel.TabIndex = 2;
            timeLabel.Text = "00:00";
            // 
            // TrainingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(timeLabel);
            Controls.Add(typingBox);
            Controls.Add(titleLabel);
            Name = "TrainingForm";
            Text = "Training";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private RichTextBox typingBox;
        private Label timeLabel;
        private System.Windows.Forms.Timer trainingTimer;
    }
}