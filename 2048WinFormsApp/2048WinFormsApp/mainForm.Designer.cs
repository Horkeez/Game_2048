namespace _2048WinFormsApp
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
            labelScoreName = new Label();
            labelScore = new Label();
            SuspendLayout();
            // 
            // labelScoreName
            // 
            labelScoreName.AutoSize = true;
            labelScoreName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelScoreName.Location = new Point(22, 26);
            labelScoreName.Name = "labelScoreName";
            labelScoreName.Size = new Size(67, 28);
            labelScoreName.TabIndex = 0;
            labelScoreName.Text = "Счет: ";
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelScore.Location = new Point(95, 26);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(24, 28);
            labelScore.TabIndex = 1;
            labelScore.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(435, 490);
            Controls.Add(labelScore);
            Controls.Add(labelScoreName);
            Name = "MainForm";
            Text = "2048";
            Load += Form1_Load;
            KeyDown += MainForm_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelScoreName;
        private Label labelScore;
    }
}
