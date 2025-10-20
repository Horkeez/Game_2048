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
    public partial class ResultsForm : Form
    {
        public ResultsForm(User userNew)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            var user = userNew;
        }

        private List<User> LoadResults()
        {
            List<User> results = UserResultsManager.GetAllResults();
            results = results.OrderByDescending(r => r.Score).ToList();
            return results;

        }
        private void ResultDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ResultsForm_Load(object sender, EventArgs e)
        {
            var users = LoadResults();

            foreach (var user in users)
            {
                ResultDataGridView.Rows.Add(user.Name, user.Score);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
