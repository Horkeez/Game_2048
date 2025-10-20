namespace _2048WinFormsApp
{
    partial class ResultsForm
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
            backButton = new Button();
            ResultDataGridView = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)ResultDataGridView).BeginInit();
            SuspendLayout();
            // 
            // backButton
            // 
            backButton.BackColor = Color.Coral;
            backButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            backButton.Location = new Point(133, 413);
            backButton.Name = "backButton";
            backButton.Size = new Size(182, 70);
            backButton.TabIndex = 0;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // ResultDataGridView
            // 
            ResultDataGridView.AllowUserToAddRows = false;
            ResultDataGridView.AllowUserToDeleteRows = false;
            ResultDataGridView.BackgroundColor = Color.Tan;
            ResultDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ResultDataGridView.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            ResultDataGridView.Location = new Point(73, 38);
            ResultDataGridView.Name = "ResultDataGridView";
            ResultDataGridView.RowHeadersWidth = 51;
            ResultDataGridView.Size = new Size(303, 334);
            ResultDataGridView.TabIndex = 1;
            ResultDataGridView.CellContentClick += ResultDataGridView_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Пользователь";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Результат";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // ResultsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(459, 550);
            Controls.Add(ResultDataGridView);
            Controls.Add(backButton);
            Name = "ResultsForm";
            Text = "ResultsForm";
            Load += ResultsForm_Load;
            ((System.ComponentModel.ISupportInitialize)ResultDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button backButton;
        private DataGridView ResultDataGridView;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}