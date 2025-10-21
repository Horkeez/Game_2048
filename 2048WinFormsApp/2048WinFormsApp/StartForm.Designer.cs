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
            radioButton4x4 = new RadioButton();
            radioButton5x5 = new RadioButton();
            radioButton6x6 = new RadioButton();
            label1 = new Label();
            SuspendLayout();
            // 
            // StartButton
            // 
            StartButton.BackColor = Color.Coral;
            StartButton.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            StartButton.ForeColor = SystemColors.ActiveCaptionText;
            StartButton.Location = new Point(123, 353);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(191, 58);
            StartButton.TabIndex = 0;
            StartButton.Text = "Старт";
            StartButton.UseVisualStyleBackColor = false;
            StartButton.Click += StartButton_Click;
            // 
            // nameUserLabel
            // 
            nameUserLabel.AutoSize = true;
            nameUserLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nameUserLabel.Location = new Point(103, 32);
            nameUserLabel.Name = "nameUserLabel";
            nameUserLabel.Size = new Size(223, 31);
            nameUserLabel.TabIndex = 1;
            nameUserLabel.Text = "Введите своё имя :";
            // 
            // nameUserTextBox
            // 
            nameUserTextBox.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nameUserTextBox.Location = new Point(71, 83);
            nameUserTextBox.Name = "nameUserTextBox";
            nameUserTextBox.Size = new Size(284, 38);
            nameUserTextBox.TabIndex = 2;
            nameUserTextBox.TextChanged += nameUserTextBox_TextChanged;
            // 
            // radioButton4x4
            // 
            radioButton4x4.AutoSize = true;
            radioButton4x4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            radioButton4x4.Location = new Point(26, 254);
            radioButton4x4.Name = "radioButton4x4";
            radioButton4x4.Size = new Size(74, 35);
            radioButton4x4.TabIndex = 3;
            radioButton4x4.TabStop = true;
            radioButton4x4.Text = "4х4";
            radioButton4x4.UseVisualStyleBackColor = true;
            radioButton4x4.CheckedChanged += radioButton4x4_CheckedChanged;
            // 
            // radioButton5x5
            // 
            radioButton5x5.AutoSize = true;
            radioButton5x5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            radioButton5x5.Location = new Point(159, 254);
            radioButton5x5.Name = "radioButton5x5";
            radioButton5x5.Size = new Size(74, 35);
            radioButton5x5.TabIndex = 4;
            radioButton5x5.TabStop = true;
            radioButton5x5.Text = "5х5";
            radioButton5x5.UseVisualStyleBackColor = true;
            radioButton5x5.CheckedChanged += radioButton5x5_CheckedChanged;
            // 
            // radioButton6x6
            // 
            radioButton6x6.AutoSize = true;
            radioButton6x6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            radioButton6x6.Location = new Point(296, 254);
            radioButton6x6.Name = "radioButton6x6";
            radioButton6x6.Size = new Size(74, 35);
            radioButton6x6.TabIndex = 5;
            radioButton6x6.TabStop = true;
            radioButton6x6.Text = "6х6";
            radioButton6x6.UseVisualStyleBackColor = true;
            radioButton6x6.CheckedChanged += radioButton6x6_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(83, 193);
            label1.Name = "label1";
            label1.Size = new Size(272, 31);
            label1.TabIndex = 6;
            label1.Text = "Выберите размер поля";
            // 
            // StartForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(430, 450);
            Controls.Add(label1);
            Controls.Add(radioButton6x6);
            Controls.Add(radioButton5x5);
            Controls.Add(radioButton4x4);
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
        private RadioButton radioButton4x4;
        private RadioButton radioButton5x5;
        private RadioButton radioButton6x6;
        private Label label1;
    }
}