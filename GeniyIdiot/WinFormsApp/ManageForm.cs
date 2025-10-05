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
    public partial class ManageForm : Form
    {
        private User _givenUser;
        public enum FormType
        {
            AddQuestionForm,
            DeleteQuestionForm,
            ResultsForm
        }

        public ManageForm(User user)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += StartForm.Closing;

            _givenUser = user;
        }

        private void ManageForm_Load(object sender, EventArgs e)
        {
            labelResultUser.Text = _givenUser.ToString();

            UsersResultRepository.Add(_givenUser);
            UsersResultRepository.Save();
        }

        private void buttonAddQuestion_Click(object sender, EventArgs e)
        {
            OpenForm(FormType.AddQuestionForm);
        }

        private void buttonDeleteQuestion_Click(object sender, EventArgs e)
        {
            OpenForm(FormType.DeleteQuestionForm);
        }

        private void buttonShowResults_Click(object sender, EventArgs e)
        {
            OpenForm(FormType.ResultsForm);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormClosing -= StartForm.Closing;
            StartForm startForm = new StartForm();
            startForm.Show();
            Close();
        }

        private void OpenForm(FormType formType)
        {
            Hide();
            Form form = null;

            switch (formType)
            {
                case FormType.AddQuestionForm:
                    form = new AddQuestionForm();
                    break;
                case FormType.DeleteQuestionForm:
                    form = new DeleteQuestionForm();
                    break;
                case FormType.ResultsForm:
                    form = new ResultsForm();
                    break;
            }

            if (form != null)
            {
                form.ShowDialog();
            }

            Show();
        }

        private void buttonExitApp_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Вы действительно хотитете закрыть приложение?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        public static void LoadData<T>(List<T> items, ListBox listBox)
        {
            listBox.Items.Clear();

            for (int i = 0; i < items.Count; i++)
            {
                listBox.Items.Add($"{i + 1}. {items[i].ToString()}");
            }
        }
    }
}