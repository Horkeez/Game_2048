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

        public ManageForm(User user)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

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
            OpenActionForm(ActionType.AddQuestion);
        }

        private void buttonDeleteQuestion_Click(object sender, EventArgs e)
        {
            OpenActionForm(ActionType.DeleteQuestion);
        }

        private void buttonShowResults_Click(object sender, EventArgs e)
        {
            OpenActionForm(ActionType.ShowResults);
        }

        private void OpenActionForm(ActionType actionType)
        {
            var actionForm = new ActionForm(actionType);
            Hide();
            actionForm.ShowDialog();
            Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
            StartForm startForm = new StartForm();
            startForm.Show();
        }
    }
}