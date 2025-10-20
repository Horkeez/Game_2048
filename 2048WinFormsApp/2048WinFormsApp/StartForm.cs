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
        private BoardSize selectedBoardSize = BoardSize.Small;

        public StartForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += StartForm_FormClosing;
        }
        private void StartForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            nameUserTextBox.Focus();
            radioButton4x4.Checked = true;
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
                MainForm mainForm = new MainForm(userName, selectedBoardSize);
                Hide();
                mainForm.Show();
            }
        }

        private void radioButton4x4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4x4.Checked)
            {
                selectedBoardSize = BoardSize.Small;
            }
        }

        private void radioButton5x5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5x5.Checked)
            {
                selectedBoardSize = BoardSize.Medium;
            }
        }

        private void radioButton6x6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6x6.Checked)
            {
                selectedBoardSize = BoardSize.Large;
            }
        }
    }
}