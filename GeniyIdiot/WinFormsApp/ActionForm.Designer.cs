namespace WinFormsApp
{
    partial class ActionForm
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
            buttonAction = new Button();
            labelForAll = new Label();
            labelAddAnswer = new Label();
            textBoxAddQuestion = new TextBox();
            textBoxAddAnswer = new TextBox();
            listBox = new ListBox();
            SuspendLayout();
            // 
            // buttonAction
            // 
            buttonAction.Font = new Font("Segoe UI Semibold", 15.8F, FontStyle.Bold);
            buttonAction.Location = new Point(304, 318);
            buttonAction.Name = "buttonAction";
            buttonAction.Size = new Size(168, 52);
            buttonAction.TabIndex = 0;
            buttonAction.Text = "Действие";
            buttonAction.UseVisualStyleBackColor = true;
            buttonAction.Click += buttonAction_Click;
            // 
            // labelForAll
            // 
            labelForAll.AutoSize = true;
            labelForAll.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelForAll.Location = new Point(304, 53);
            labelForAll.Name = "labelForAll";
            labelForAll.Size = new Size(153, 28);
            labelForAll.TabIndex = 1;
            labelForAll.Text = "Главный лэйбл";
            // 
            // labelAddAnswer
            // 
            labelAddAnswer.AutoSize = true;
            labelAddAnswer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelAddAnswer.Location = new Point(304, 188);
            labelAddAnswer.Name = "labelAddAnswer";
            labelAddAnswer.Size = new Size(179, 28);
            labelAddAnswer.TabIndex = 2;
            labelAddAnswer.Text = "Напишите ответ :";
            // 
            // textBoxAddQuestion
            // 
            textBoxAddQuestion.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBoxAddQuestion.Location = new Point(68, 84);
            textBoxAddQuestion.Name = "textBoxAddQuestion";
            textBoxAddQuestion.Size = new Size(660, 31);
            textBoxAddQuestion.TabIndex = 3;
            // 
            // textBoxAddAnswer
            // 
            textBoxAddAnswer.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBoxAddAnswer.Location = new Point(304, 231);
            textBoxAddAnswer.Name = "textBoxAddAnswer";
            textBoxAddAnswer.Size = new Size(168, 31);
            textBoxAddAnswer.TabIndex = 4;
            // 
            // listBox
            // 
            listBox.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            listBox.FormattingEnabled = true;
            listBox.Location = new Point(68, 122);
            listBox.Name = "listBox";
            listBox.Size = new Size(660, 50);
            listBox.TabIndex = 5;
            // 
            // ActionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox);
            Controls.Add(textBoxAddAnswer);
            Controls.Add(textBoxAddQuestion);
            Controls.Add(labelAddAnswer);
            Controls.Add(labelForAll);
            Controls.Add(buttonAction);
            Name = "ActionForm";
            Text = "ActionForm";
            Load += ActionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonAction;
        private Label labelForAll;
        private Label labelAddAnswer;
        private TextBox textBoxAddQuestion;
        private TextBox textBoxAddAnswer;
        private ListBox listBox;
    }
}