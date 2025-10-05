namespace WinFormsApp
{
    partial class DeleteQuestionForm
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
            listBoxQuestions = new ListBox();
            labelForAll = new Label();
            buttonAction = new Button();
            buttonBack = new Button();
            SuspendLayout();
            // 
            // listBoxQuestions
            // 
            listBoxQuestions.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            listBoxQuestions.FormattingEnabled = true;
            listBoxQuestions.Location = new Point(76, 114);
            listBoxQuestions.Name = "listBoxQuestions";
            listBoxQuestions.Size = new Size(660, 165);
            listBoxQuestions.TabIndex = 8;
            // 
            // labelForAll
            // 
            labelForAll.AutoSize = true;
            labelForAll.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelForAll.Location = new Point(248, 61);
            labelForAll.Name = "labelForAll";
            labelForAll.Size = new Size(314, 28);
            labelForAll.TabIndex = 7;
            labelForAll.Text = "Выберите вопрос для удаления";
            // 
            // buttonAction
            // 
            buttonAction.Font = new Font("Segoe UI Semibold", 15.8F, FontStyle.Bold);
            buttonAction.Location = new Point(306, 332);
            buttonAction.Name = "buttonAction";
            buttonAction.Size = new Size(168, 52);
            buttonAction.TabIndex = 6;
            buttonAction.Text = "Удалить";
            buttonAction.UseVisualStyleBackColor = true;
            buttonAction.Click += buttonAction_Click;
            // 
            // buttonBack
            // 
            buttonBack.Font = new Font("Segoe UI Semibold", 15.8F, FontStyle.Bold);
            buttonBack.Location = new Point(649, 374);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(124, 52);
            buttonBack.TabIndex = 10;
            buttonBack.Text = "Назад";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // DeleteQuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonBack);
            Controls.Add(listBoxQuestions);
            Controls.Add(labelForAll);
            Controls.Add(buttonAction);
            Name = "DeleteQuestionForm";
            Text = "DeleteQuestionForm";
            Load += DeleteQuestionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxQuestions;
        private Label labelForAll;
        private Button buttonAction;
        private Button buttonBack;
    }
}