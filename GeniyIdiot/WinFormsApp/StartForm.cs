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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp
{
    public partial class StartForm : Form
    {
        public static string UserName;

        public StartForm()
        {
            InitializeComponent();
        }

        private void startGameButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userNameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите Ваше имя!", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            UserName = userNameTextBox.Text;

            MainForm mainForm = new MainForm();

            Hide();

            mainForm.Show();

            mainForm.FormClosed += (sender, e) => Close();
        }
    }
}
