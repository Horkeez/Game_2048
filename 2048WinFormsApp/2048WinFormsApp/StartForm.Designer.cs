namespace _2048WinFormsApp
{
    partial class StartForm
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
            StartButton = new Button();
            nameUserLabel = new Label();
            nameUserTextBox = new TextBox();
            SuspendLayout();
            // 
            // StartButton
            // 
            StartButton.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            StartButton.Location = new Point(123, 353);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(191, 58);
            StartButton.TabIndex = 0;
            StartButton.Text = "Старт";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // nameUserLabel
            // 
            nameUserLabel.AutoSize = true;
            nameUserLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nameUserLabel.Location = new Point(107, 100);
            nameUserLabel.Name = "nameUserLabel";
            nameUserLabel.Size = new Size(223, 31);
            nameUserLabel.TabIndex = 1;
            nameUserLabel.Text = "Введите своё имя :";
            // 
            // nameUserTextBox
            // 
            nameUserTextBox.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nameUserTextBox.Location = new Point(69, 156);
            nameUserTextBox.Name = "nameUserTextBox";
            nameUserTextBox.Size = new Size(284, 38);
            nameUserTextBox.TabIndex = 2;
            nameUserTextBox.TextChanged += nameUserTextBox_TextChanged;
            // 
            // StartForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 450);
            Controls.Add(nameUserTextBox);
            Controls.Add(nameUserLabel);
            Controls.Add(StartButton);
            Name = "StartForm";
            Text = "StartForm";
            Load += StartForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button StartButton;
        private Label nameUserLabel;
        private TextBox nameUserTextBox;
    }
}