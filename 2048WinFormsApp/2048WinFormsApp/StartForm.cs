using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2048WinFormsApp
{
    public partial class StartForm : Form
    {
        private string userName;
        public StartForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            nameUserTextBox.Focus();
        }
        private void nameUserTextBox_TextChanged(object sender, EventArgs e)
        {
            userName = nameUserTextBox.Text;
        }
        private void StartButton_Click(object sender, EventArgs e)
        {
            if (nameUserTextBox.Text == string.Empty)
            {
                MessageBox.Show("Введите имя пользователя!", "Ошибка", MessageBoxButtons.OK);
            }
            else
            {
                MainForm mainForm = new MainForm(userName);

                Hide();

                mainForm.Show();
            }
        }
    }
}
