namespace WinFormsApp
{
    partial class ManageForm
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
            buttonAddQuestion = new Button();
            buttonDeleteQuestion = new Button();
            buttonShowResults = new Button();
            label1 = new Label();
            button1 = new Button();
            labelResultUser = new Label();
            buttonExitApp = new Button();
            SuspendLayout();
            // 
            // buttonAddQuestion
            // 
            buttonAddQuestion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonAddQuestion.ForeColor = Color.Green;
            buttonAddQuestion.Location = new Point(130, 211);
            buttonAddQuestion.Name = "buttonAddQuestion";
            buttonAddQuestion.Size = new Size(137, 84);
            buttonAddQuestion.TabIndex = 0;
            buttonAddQuestion.Text = "Добавить вопрос";
            buttonAddQuestion.UseVisualStyleBackColor = true;
            buttonAddQuestion.Click += buttonAddQuestion_Click;
            // 
            // buttonDeleteQuestion
            // 
            buttonDeleteQuestion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonDeleteQuestion.ForeColor = Color.Red;
            buttonDeleteQuestion.Location = new Point(130, 327);
            buttonDeleteQuestion.Name = "buttonDeleteQuestion";
            buttonDeleteQuestion.Size = new Size(137, 84);
            buttonDeleteQuestion.TabIndex = 1;
            buttonDeleteQuestion.Text = "Удалить вопрос";
            buttonDeleteQuestion.UseVisualStyleBackColor = true;
            buttonDeleteQuestion.Click += buttonDeleteQuestion_Click;
            // 
            // buttonShowResults
            // 
            buttonShowResults.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonShowResults.ForeColor = Color.RoyalBlue;
            buttonShowResults.Location = new Point(448, 211);
            buttonShowResults.Name = "buttonShowResults";
            buttonShowResults.Size = new Size(134, 84);
            buttonShowResults.TabIndex = 2;
            buttonShowResults.Text = "Показать результаты";
            buttonShowResults.UseVisualStyleBackColor = true;
            buttonShowResults.Click += buttonShowResults_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(215, 118);
            label1.Name = "label1";
            label1.Size = new Size(291, 38);
            label1.TabIndex = 3;
            label1.Text = "Выберите действие :";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.DarkOrange;
            button1.Location = new Point(448, 327);
            button1.Name = "button1";
            button1.Size = new Size(134, 84);
            button1.TabIndex = 4;
            button1.Text = "Начать заново";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelResultUser
            // 
            labelResultUser.AutoSize = true;
            labelResultUser.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelResultUser.Location = new Point(33, 40);
            labelResultUser.Name = "labelResultUser";
            labelResultUser.Size = new Size(101, 28);
            labelResultUser.TabIndex = 5;
            labelResultUser.Text = "Результат";
            // 
            // buttonExitApp
            // 
            buttonExitApp.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonExitApp.Location = new Point(688, 382);
            buttonExitApp.Name = "buttonExitApp";
            buttonExitApp.Size = new Size(100, 56);
            buttonExitApp.TabIndex = 6;
            buttonExitApp.Text = "Выйти";
            buttonExitApp.UseVisualStyleBackColor = true;
            buttonExitApp.Click += buttonExitApp_Click;
            // 
            // ManageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonExitApp);
            Controls.Add(labelResultUser);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(buttonShowResults);
            Controls.Add(buttonDeleteQuestion);
            Controls.Add(buttonAddQuestion);
            Name = "ManageForm";
            Text = "ManageForm";
            Load += ManageForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonAddQuestion;
        private Button buttonDeleteQuestion;
        private Button buttonShowResults;
        private Label label1;
        private Button button1;
        private Label labelResultUser;
        private Button buttonExitApp;
    }
}