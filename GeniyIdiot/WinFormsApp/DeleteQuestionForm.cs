using GeniyIdiotConsoleApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class DeleteQuestionForm : Form
    {
        public DeleteQuestionForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void DeleteQuestionForm_Load(object sender, EventArgs e)
        {
            QuestionsRepository.Initialize();
            ManageForm.LoadData(QuestionsRepository.GetAll(), listBoxQuestions);
        }

        private void buttonAction_Click(object sender, EventArgs e)
        {
            if (listBoxQuestions.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите вопрос для удаления!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = listBoxQuestions.SelectedIndex;
            QuestionsRepository.DeleteByIndex(index);

            MessageBox.Show("Вопрос успешно удален!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
