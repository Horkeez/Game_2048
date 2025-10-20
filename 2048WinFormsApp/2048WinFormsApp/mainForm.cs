namespace _2048WinFormsApp
{
    public enum BoardSize
    {
        Small = 4,
        Medium = 5,
        Large = 6
    }

    public partial class MainForm : Form
    {
        private BoardSize currentBoardSize;
        private Label[,] labelsMap;
        private int startPositionLabelX = 25;
        private int startPositionLabelY = 85;
        private int distanseLabel = 15;
        private static Random random = new Random();
        private int score = 0;
        private int bestScore = 0;
        private string userName;

        private readonly Dictionary<BoardSize, (int labelSize, int formWidth, int formHeight)> boardSizeSettings =
            new Dictionary<BoardSize, (int labelSize, int formWidth, int formHeight)>()
        {
            { BoardSize.Small, (90, 450, 550) },
            { BoardSize.Medium, (75, 480, 580) },
            { BoardSize.Large, (65, 520, 620) }
        };

        public MainForm(string name, BoardSize boardSize)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            userName = name;
            currentBoardSize = boardSize;
            FormClosing += MainForm_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyBoardSizeSettings();
            InitMap();
            GenerateNumber();
            ShowScore();
            CalculateBestScore();
        }

        private void CalculateBestScore()
        {
            var users = UserResultsManager.GetAllResults();
            if (users.Count == 0)
            {
                return;
            }

            bestScore = users[0].Score;
            foreach (var user in users)
            {
                if (user.Score > bestScore)
                {
                    bestScore = user.Score;
                }
            }

            ShowBestScore();
        }

        private void ShowBestScore()
        {
            if (score > bestScore)
            {
                bestScore = score;
            }

            bestScoreLabel.Text = bestScore.ToString();
        }

        private void ShowScore()
        {
            labelScore.Text = score.ToString();
        }

        private void ApplyBoardSizeSettings()
        {
            var settings = boardSizeSettings[currentBoardSize];
            this.ClientSize = new Size(settings.formWidth, settings.formHeight);
        }

        private void InitMap()
        {
            int mapSize = (int)currentBoardSize;
            labelsMap = new Label[mapSize, mapSize];

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    var newLabel = CreateLabel(i, j);
                    Controls.Add(newLabel);
                    labelsMap[i, j] = newLabel;
                }
            }
        }

        private void GenerateNumber()
        {
            int mapSize = (int)currentBoardSize;
            List<(int row, int column)> emptyCells = new List<(int row, int column)>();
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        emptyCells.Add((i, j));
                    }
                }
            }

            if (emptyCells.Count > 0)
            {
                int randomNumber;
                int rand = new Random().Next(1, 101);
                int randomIndex = random.Next(emptyCells.Count);
                var (row, column) = emptyCells[randomIndex];

                if (rand >= 75)
                {
                    randomNumber = 2;
                }
                else
                {
                    randomNumber = 4;
                }
                labelsMap[row, column].Text = randomNumber.ToString();
                UpdateTileStyle(labelsMap[row, column]);
            }
        }

        private void UpdateTileStyle(Label label)
        {
            if (string.IsNullOrEmpty(label.Text))
            {
                label.BackColor = TileStyle.GetColorForValue(0);
                return;
            }

            int value = int.Parse(label.Text);

            label.BackColor = TileStyle.GetColorForValue(value);

            float fontSize = TileStyle.GetFontSizeForValue(value);
            label.Font = new Font(label.Font.FontFamily, fontSize, FontStyle.Bold, GraphicsUnit.Point, 204);

            label.ForeColor = TileStyle.GetTextColorForValue(value);
        }

        private bool Win()
        {
            int mapSize = (int)currentBoardSize;
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text == "2048")
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool EndGame()
        {
            int mapSize = (int)currentBoardSize;
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        return false;
                    }
                }
            }

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize - 1; j++)
                {
                    if (labelsMap[i, j].Text == labelsMap[i, j + 1].Text)
                    {
                        return false;
                    }
                }
            }

            for (int i = 0; i < mapSize - 1; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text == labelsMap[i + 1, j].Text)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private Label CreateLabel(int indexRow, int indexColum)
        {
            var label = new Label();
            int labelSize = boardSizeSettings[currentBoardSize].labelSize;

            label.BackColor = TileStyle.GetColorForValue(0);
            label.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label.Name = "0";
            label.Size = new Size(labelSize, labelSize);
            label.TabIndex = 0;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Text = string.Empty;
            int x = startPositionLabelX + indexColum * (labelSize + distanseLabel);
            int y = startPositionLabelY + indexRow * (labelSize + distanseLabel);
            label.Location = new Point(x, y);
            return label;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            bool moved = false;

            switch (e.KeyCode)
            {
                case Keys.Right:
                    moved = PressButtonRight();
                    break;
                case Keys.Left:
                    moved = PressButtonLeft();
                    break;
                case Keys.Up:
                    moved = PressButtonUp();
                    break;
                case Keys.Down:
                    moved = PressButtonDown();
                    break;
            }

            if (moved)
            {
                GenerateNumber();
                ShowScore();
                ShowBestScore();
            }

            if (Win())
            {
                UserResultsManager.SaveResult(new User(userName, score));
                MessageBox.Show("Поздравляем! Вы достигли 2048!");
                return;
            }
            else if (EndGame())
            {
                UserResultsManager.SaveResult(new User(userName, score));
                MessageBox.Show("Game OVER!");
                return;
            }
        }

        private bool PressButtonRight()
        {
            int mapSize = (int)currentBoardSize;
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = mapSize - 1; j >= 0; j--)
                {
                    if (labelsMap[i, j].Text != string.Empty)
                    {
                        for (int k = j - 1; k >= 0; k--)
                        {
                            if (labelsMap[i, k].Text != string.Empty)
                            {
                                if (labelsMap[i, j].Text == labelsMap[i, k].Text)
                                {
                                    var number = int.Parse(labelsMap[i, j].Text);
                                    score += number * 2;
                                    labelsMap[i, j].Text = (number * 2).ToString();
                                    labelsMap[i, k].Text = string.Empty;
                                    UpdateTileStyle(labelsMap[i, j]);
                                    UpdateTileStyle(labelsMap[i, k]);
                                }
                                break;
                            }
                        }
                    }
                }
            }

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = mapSize - 1; j >= 0; j--)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        for (int k = j - 1; k >= 0; k--)
                        {
                            if (labelsMap[i, k].Text != string.Empty)
                            {
                                labelsMap[i, j].Text = labelsMap[i, k].Text;
                                labelsMap[i, k].Text = string.Empty;
                                UpdateTileStyle(labelsMap[i, j]);
                                UpdateTileStyle(labelsMap[i, k]);
                                break;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private bool PressButtonLeft()
        {
            int mapSize = (int)currentBoardSize;
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text != string.Empty)
                    {
                        for (int k = j + 1; k < mapSize; k++)
                        {
                            if (labelsMap[i, k].Text != string.Empty)
                            {
                                if (labelsMap[i, j].Text == labelsMap[i, k].Text)
                                {
                                    var number = int.Parse(labelsMap[i, j].Text);
                                    score += number * 2;
                                    labelsMap[i, j].Text = (number * 2).ToString();
                                    labelsMap[i, k].Text = string.Empty;
                                    UpdateTileStyle(labelsMap[i, j]);
                                    UpdateTileStyle(labelsMap[i, k]);
                                }
                                break;
                            }
                        }
                    }
                }
            }

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        for (int k = j + 1; k < mapSize; k++)
                        {
                            if (labelsMap[i, k].Text != string.Empty)
                            {
                                labelsMap[i, j].Text = labelsMap[i, k].Text;
                                labelsMap[i, k].Text = string.Empty;
                                UpdateTileStyle(labelsMap[i, j]);
                                UpdateTileStyle(labelsMap[i, k]);
                                break;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private bool PressButtonUp()
        {
            int mapSize = (int)currentBoardSize;
            for (int j = 0; j < mapSize; j++)
            {
                for (int i = 0; i < mapSize; i++)
                {
                    if (labelsMap[i, j].Text != string.Empty)
                    {
                        for (int k = i + 1; k < mapSize; k++)
                        {
                            if (labelsMap[k, j].Text != string.Empty)
                            {
                                if (labelsMap[i, j].Text == labelsMap[k, j].Text)
                                {
                                    var number = int.Parse(labelsMap[i, j].Text);
                                    score += number * 2;
                                    labelsMap[i, j].Text = (number * 2).ToString();
                                    labelsMap[k, j].Text = string.Empty;
                                    UpdateTileStyle(labelsMap[i, j]);
                                    UpdateTileStyle(labelsMap[k, j]);
                                }
                                break;
                            }
                        }
                    }
                }
            }

            for (int j = 0; j < mapSize; j++)
            {
                for (int i = 0; i < mapSize; i++)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        for (int k = i + 1; k < mapSize; k++)
                        {
                            if (labelsMap[k, j].Text != string.Empty)
                            {
                                labelsMap[i, j].Text = labelsMap[k, j].Text;
                                labelsMap[k, j].Text = string.Empty;
                                UpdateTileStyle(labelsMap[i, j]);
                                UpdateTileStyle(labelsMap[k, j]);
                                break;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private bool PressButtonDown()
        {
            int mapSize = (int)currentBoardSize;
            for (int j = 0; j < mapSize; j++)
            {
                for (int i = mapSize - 1; i >= 0; i--)
                {
                    if (labelsMap[i, j].Text != string.Empty)
                    {
                        for (int k = i - 1; k >= 0; k--)
                        {
                            if (labelsMap[k, j].Text != string.Empty)
                            {
                                if (labelsMap[i, j].Text == labelsMap[k, j].Text)
                                {
                                    var number = int.Parse(labelsMap[i, j].Text);
                                    score += number * 2;
                                    labelsMap[i, j].Text = (number * 2).ToString();
                                    labelsMap[k, j].Text = string.Empty;
                                    UpdateTileStyle(labelsMap[i, j]);
                                    UpdateTileStyle(labelsMap[k, j]);
                                }
                                break;
                            }
                        }
                    }
                }
            }

            for (int j = 0; j < mapSize; j++)
            {
                for (int i = mapSize - 1; i >= 0; i--)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        for (int k = i - 1; k >= 0; k--)
                        {
                            if (labelsMap[k, j].Text != string.Empty)
                            {
                                labelsMap[i, j].Text = labelsMap[k, j].Text;
                                labelsMap[k, j].Text = string.Empty;
                                UpdateTileStyle(labelsMap[i, j]);
                                UpdateTileStyle(labelsMap[k, j]);
                                break;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void RestartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Нажимай на стрелки и набери как можно больше очков !");
        }

        private void ResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resultForm = new ResultsForm(new User(userName, score));
            resultForm.ShowDialog(this);
        }
    }
}