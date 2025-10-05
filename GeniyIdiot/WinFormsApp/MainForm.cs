using GeniyIdiotConsoleApp;

namespace WinFormsApp
{
    public partial class MainForm : Form
    {
        private List<Question> _questions;
        private int _currentIndexQuestion;
        private Question _currentQuestion;
        private User _user;
        private Diagnose _diagnose;
        private int _countQuestions;
        private int _numberQuestion;
        private string _userName;

        public MainForm(string userName)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += StartForm.Closing;

            _userName = userName;
        }
        private void mainForm_Load(object sender, EventArgs e)
        {
            QuestionsRepository.Initialize();

            _questions = QuestionsRepository.GetMixedQuestions();
            _countQuestions = _questions.Count;
            ShowNextQuestion();
            questionTextLabel.Text = _currentQuestion.Text;
            _diagnose = new Diagnose(_countQuestions);
        }

        private void ShowNextQuestion()
        {
            if (_currentIndexQuestion < _countQuestions)
            {
                _currentQuestion = _questions[_currentIndexQuestion];
                _currentIndexQuestion++;
                questionTextLabel.Text = _currentQuestion.Text;
                _numberQuestion++;
                numberQuestionLabel.Text = $"Вопрос № {_numberQuestion.ToString()}";
                userAnswerTextBox.Text = string.Empty;
                userAnswerTextBox.Focus();
            }
            else
            {
                _user = new User(_userName, _diagnose);
                questionTextLabel.Text = string.Empty;
                numberQuestionLabel.Text = string.Empty;
                userAnswerTextBox.Text = string.Empty;

                Hide();

                ManageForm manageForm = new ManageForm(_user);
                manageForm.Show();
            }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            var userAnswer = userAnswerTextBox.Text;
            if (GetValidUserResponse(userAnswer))
            {
                if (Convert.ToInt32(userAnswer) == _currentQuestion.Answer)
                {
                    _diagnose.CounterCorrectAnswers++;
                }
                ShowNextQuestion();
            }
        }

        private bool GetValidUserResponse(string answer)
        {
            try
            {
                Convert.ToInt32(answer);
                return true;
            }
            catch (FormatException)
            {
                MessageBox.Show("Вы ввели не числовое значение, попробуйте еще раз", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (OverflowException)
            {
                MessageBox.Show("Вы ввели слишком большое число", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
