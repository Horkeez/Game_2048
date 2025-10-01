using GeniyIdiotConsoleApp;

namespace WinFormsApp
{
    public partial class mainForm : Form
    {
        private List<Question> _questions;
        private int _currentIndexQuestion;
        private Question _currentQuestion;
        private User _user;
        private Diagnose _diagnose;
        private int _countQuestions;
        private string _userName;
        private int _numberQuestion;

        public mainForm()
        {
            InitializeComponent();
            startPanel.Visible = true;
            gamePanel.Visible = false;
        }
        private void mainForm_Load(object sender, EventArgs e)
        {
            QuestionsRepository.Initialize();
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
                resultUserLabel.Text = _user.ToString();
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

        private void startGameButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userNameTexBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите Ваше имя!", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _userName = userNameTexBox.Text;

            startPanel.Visible = false;
            gamePanel.Visible = true;

            _questions = QuestionsRepository.GetMixedQuestions();
            _countQuestions = _questions.Count;
            ShowNextQuestion();
            resultUserLabel.Text = null;
            questionTextLabel.Text = _currentQuestion.Text;
            _diagnose = new Diagnose(_countQuestions);
        }
    }
}
