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
            menuStrip1 = new MenuStrip();
            менюToolStripMenuItem = new ToolStripMenuItem();
            правилаToolStripMenuItem = new ToolStripMenuItem();
            перезапуститьToolStripMenuItem = new ToolStripMenuItem();
            выйтиToolStripMenuItem = new ToolStripMenuItem();
            результатыToolStripMenuItem = new ToolStripMenuItem();
            bestScoreLabel = new Label();
            bestLabel = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // labelScoreName
            // 
            labelScoreName.AutoSize = true;
            labelScoreName.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelScoreName.Location = new Point(12, 44);
            labelScoreName.Name = "labelScoreName";
            labelScoreName.Size = new Size(60, 25);
            labelScoreName.TabIndex = 0;
            labelScoreName.Text = "Счет: ";
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelScore.Location = new Point(78, 44);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(22, 25);
            labelScore.TabIndex = 1;
            labelScore.Text = "0";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { менюToolStripMenuItem, результатыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(443, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // менюToolStripMenuItem
            // 
            менюToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { правилаToolStripMenuItem, перезапуститьToolStripMenuItem, выйтиToolStripMenuItem });
            менюToolStripMenuItem.Name = "менюToolStripMenuItem";
            менюToolStripMenuItem.Size = new Size(65, 24);
            менюToolStripMenuItem.Text = "Меню";
            // 
            // правилаToolStripMenuItem
            // 
            правилаToolStripMenuItem.Name = "правилаToolStripMenuItem";
            правилаToolStripMenuItem.Size = new Size(195, 26);
            правилаToolStripMenuItem.Text = "Правила игры";
            правилаToolStripMenuItem.Click += RulesToolStripMenuItem_Click;
            // 
            // перезапуститьToolStripMenuItem
            // 
            перезапуститьToolStripMenuItem.Name = "перезапуститьToolStripMenuItem";
            перезапуститьToolStripMenuItem.Size = new Size(195, 26);
            перезапуститьToolStripMenuItem.Text = "Начать заново";
            перезапуститьToolStripMenuItem.Click += RestartToolStripMenuItem_Click;
            // 
            // выйтиToolStripMenuItem
            // 
            выйтиToolStripMenuItem.Name = "выйтиToolStripMenuItem";
            выйтиToolStripMenuItem.Size = new Size(195, 26);
            выйтиToolStripMenuItem.Text = "Выйти";
            выйтиToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
            // 
            // результатыToolStripMenuItem
            // 
            результатыToolStripMenuItem.Name = "результатыToolStripMenuItem";
            результатыToolStripMenuItem.Size = new Size(100, 24);
            результатыToolStripMenuItem.Text = "Результаты";
            результатыToolStripMenuItem.Click += ResultsToolStripMenuItem_Click;
            // 
            // bestScoreLabel
            // 
            bestScoreLabel.AutoSize = true;
            bestScoreLabel.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            bestScoreLabel.Location = new Point(352, 44);
            bestScoreLabel.Name = "bestScoreLabel";
            bestScoreLabel.Size = new Size(22, 25);
            bestScoreLabel.TabIndex = 4;
            bestScoreLabel.Text = "0";
            // 
            // bestLabel
            // 
            bestLabel.AutoSize = true;
            bestLabel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            bestLabel.Location = new Point(262, 44);
            bestLabel.Name = "bestLabel";
            bestLabel.Size = new Size(84, 23);
            bestLabel.TabIndex = 3;
            bestLabel.Text = "Лучший: ";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(443, 479);
            Controls.Add(bestScoreLabel);
            Controls.Add(bestLabel);
            Controls.Add(labelScore);
            Controls.Add(labelScoreName);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "2048";
            Load += Form1_Load;
            KeyDown += MainForm_KeyDown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelScoreName;
        private Label labelScore;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem менюToolStripMenuItem;
        private ToolStripMenuItem правилаToolStripMenuItem;
        private ToolStripMenuItem перезапуститьToolStripMenuItem;
        private ToolStripMenuItem выйтиToolStripMenuItem;
        private ToolStripMenuItem результатыToolStripMenuItem;
        private Label bestScoreLabel;
        private Label bestLabel;
    }
}
