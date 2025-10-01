namespace WinFormsApp
{
    partial class mainForm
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
            gamePanel = new Panel();
            nextButton = new Button();
            questionTextLabel = new Label();
            numberQuestionLabel = new Label();
            userAnswerTextBox = new TextBox();
            startPanel = new Panel();
            startGameButton = new Button();
            namePromptLabel = new Label();
            userNameTexBox = new TextBox();
            resultUserLabel = new Label();
            gamePanel.SuspendLayout();
            startPanel.SuspendLayout();
            SuspendLayout();
            // 
            // gamePanel
            // 
            gamePanel.Controls.Add(resultUserLabel);
            gamePanel.Controls.Add(nextButton);
            gamePanel.Controls.Add(questionTextLabel);
            gamePanel.Controls.Add(numberQuestionLabel);
            gamePanel.Controls.Add(userAnswerTextBox);
            gamePanel.Location = new Point(12, 66);
            gamePanel.Name = "gamePanel";
            gamePanel.Size = new Size(751, 366);
            gamePanel.TabIndex = 5;
            // 
            // nextButton
            // 
            nextButton.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nextButton.Location = new Point(158, 218);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(235, 87);
            nextButton.TabIndex = 0;
            nextButton.Text = "Далее";
            nextButton.UseVisualStyleBackColor = true;
            nextButton.Click += nextButton_Click;
            // 
            // questionTextLabel
            // 
            questionTextLabel.AutoSize = true;
            questionTextLabel.Font = new Font("Segoe UI", 10F);
            questionTextLabel.Location = new Point(16, 77);
            questionTextLabel.Name = "questionTextLabel";
            questionTextLabel.Size = new Size(131, 23);
            questionTextLabel.TabIndex = 2;
            questionTextLabel.Text = "Текст вопроса :";
            // 
            // numberQuestionLabel
            // 
            numberQuestionLabel.AutoSize = true;
            numberQuestionLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numberQuestionLabel.Location = new Point(227, 36);
            numberQuestionLabel.Name = "numberQuestionLabel";
            numberQuestionLabel.Size = new Size(80, 28);
            numberQuestionLabel.TabIndex = 1;
            numberQuestionLabel.Text = "Вопрос";
            // 
            // userAnswerTextBox
            // 
            userAnswerTextBox.Font = new Font("Segoe UI", 12F);
            userAnswerTextBox.Location = new Point(158, 156);
            userAnswerTextBox.Name = "userAnswerTextBox";
            userAnswerTextBox.Size = new Size(235, 34);
            userAnswerTextBox.TabIndex = 3;
            // 
            // startPanel
            // 
            startPanel.Controls.Add(startGameButton);
            startPanel.Controls.Add(namePromptLabel);
            startPanel.Controls.Add(userNameTexBox);
            startPanel.Location = new Point(12, 42);
            startPanel.Name = "startPanel";
            startPanel.Size = new Size(801, 462);
            startPanel.TabIndex = 4;
            // 
            // startGameButton
            // 
            startGameButton.Font = new Font("Segoe UI", 45F, FontStyle.Bold);
            startGameButton.Location = new Point(141, 257);
            startGameButton.Name = "startGameButton";
            startGameButton.Size = new Size(358, 134);
            startGameButton.TabIndex = 1;
            startGameButton.Text = "Старт";
            startGameButton.UseVisualStyleBackColor = true;
            startGameButton.Click += startGameButton_Click;
            // 
            // namePromptLabel
            // 
            namePromptLabel.AutoSize = true;
            namePromptLabel.Font = new Font("Segoe UI", 20F);
            namePromptLabel.Location = new Point(152, 44);
            namePromptLabel.Name = "namePromptLabel";
            namePromptLabel.Size = new Size(347, 46);
            namePromptLabel.TabIndex = 5;
            namePromptLabel.Text = "Напишите свое имя :";
            // 
            // userNameTexBox
            // 
            userNameTexBox.Font = new Font("Segoe UI", 16F);
            userNameTexBox.Location = new Point(141, 154);
            userNameTexBox.Name = "userNameTexBox";
            userNameTexBox.Size = new Size(358, 43);
            userNameTexBox.TabIndex = 4;
            // 
            // resultUserLabel
            // 
            resultUserLabel.AutoSize = true;
            resultUserLabel.Font = new Font("Segoe UI", 12F);
            resultUserLabel.Location = new Point(16, 109);
            resultUserLabel.Name = "resultUserLabel";
            resultUserLabel.Size = new Size(73, 28);
            resultUserLabel.TabIndex = 4;
            resultUserLabel.Text = "Итог - ";
            // 
            // mainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 528);
            Controls.Add(gamePanel);
            Controls.Add(startPanel);
            Name = "mainForm";
            Text = "Гений Идиот";
            Load += mainForm_Load;
            gamePanel.ResumeLayout(false);
            gamePanel.PerformLayout();
            startPanel.ResumeLayout(false);
            startPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button nextButton;
        private Label numberQuestionLabel;
        private Label questionTextLabel;
        private TextBox userAnswerTextBox;
        private Panel startPanel;
        private Button startGameButton;
        private Label namePromptLabel;
        private TextBox userNameTexBox;
        private Panel gamePanel;
        private Label resultUserLabel;
    }
}
