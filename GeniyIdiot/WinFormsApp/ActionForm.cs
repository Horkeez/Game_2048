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
    public enum ActionType
    {
        AddQuestion,
        DeleteQuestion,
        ShowResults
    }

    public partial class ActionForm : Form
    {
        private ActionType _actionType;

        public ActionForm(ActionType actionType)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            _actionType = actionType;

            Load += ActionForm_Load;
        }

        private void ActionForm_Load(object sender, EventArgs e)
        {
            QuestionsRepository.Initialize();

            HideAllControls();

            switch (_actionType)
            {
                case ActionType.AddQuestion:
                    SetupAddQuestions();
                    break;
                case ActionType.DeleteQuestion:
                    SetupDeleteQuestions();
                    break;
                case ActionType.ShowResults:
                    SetupShowResults();
                    break;
            }
        }

        private void buttonAction_Click(object sender, EventArgs e)
        {
            switch (_actionType)
            {
                case ActionType.AddQuestion:
                    AddQuestion();
                    break;
                case ActionType.DeleteQuestion:
                    DeleteQuestion();
                    break;
                case ActionType.ShowResults:
                    Close();
                    break;
            }
        }

        private void HideAllControls()
        {
            buttonAction.Hide();
            labelAddAnswer.Hide();
            labelForAll.Hide();
            listBox.Hide();
            textBoxAddAnswer.Hide();
            textBoxAddQuestion.Hide();
        }

        private void SetupAddQuestions()
        {
            labelForAll.Text = "Напишите вопрос";
            labelForAll.Show();

            textBoxAddQuestion.Show();
            labelAddAnswer.Show();
            textBoxAddAnswer.Show();

            buttonAction.Text = "Добавить";
            buttonAction.Show();
        }

        private void SetupDeleteQuestions()
        {
            labelForAll.Text = "Выберите вопрос для удаления";
            labelForAll.Show();
            listBox.Size = new Size(660, 150);
            listBox.Show();
            buttonAction.Text = "Удалить";
            buttonAction.Show();

            LoadData(QuestionsRepository.GetAll());
        }

        private void SetupShowResults()
        {
            labelForAll.Text = "Все результаты";
            labelForAll.Show();
            listBox.Size = new Size(660, 150);
            listBox.Show();
            buttonAction.Text = "Назад";
            buttonAction.Show();

            LoadData(UsersResultRepository.GetAllStrings());
        }

        private void LoadData<T>(List<T> items)
        {
            listBox.Items.Clear();

            for (int i = 0; i < items.Count; i++)
            {
                listBox.Items.Add($"{i + 1}. {items[i].ToString()}");
            }
        }

        private void AddQuestion()
        {
            if (string.IsNullOrWhiteSpace(textBoxAddQuestion.Text))
            {
                MessageBox.Show("Пожалуйста, введите текст вопроса!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxAddAnswer.Text, out int answer))
            {
                MessageBox.Show("Ответ должен быть целым числом!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            QuestionsRepository.Add(textBoxAddQuestion.Text, answer);

            MessageBox.Show("Вопрос успешно добавлен!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close();
        }

        private void DeleteQuestion()
        {
            if (listBox.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите вопрос для удаления!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = listBox.SelectedIndex;
            QuestionsRepository.DeleteByIndex(index);

            MessageBox.Show("Вопрос успешно удален!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}