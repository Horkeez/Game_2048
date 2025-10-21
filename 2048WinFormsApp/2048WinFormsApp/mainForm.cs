namespace _2048WinFormsApp
{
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
        private const int BaseStandardTileSize = 90;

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
                int rand = random.Next(1, 101);
                int randomIndex = random.Next(emptyCells.Count);
                var (row, column) = emptyCells[randomIndex];

                if (rand >= 75)
                {
                    randomNumber = 4;
                }
                else
                {
                    randomNumber = 2;
                }
                SetCellValue(labelsMap[row, column], randomNumber.ToString());
            }
        }

        private void SetCellValue(Label label, string value)
        {
            label.Text = value;
            OnCellValueChanged(label);
        }

        private void OnCellValueChanged(Label label)
        {
            UpdateTileStyle(label);
        }

        private void UpdateTileStyle(Label label)
        {
            if (string.IsNullOrEmpty(label.Text))
            {
                label.BackColor = TileStyle.GetColorForValue(TileStyle.EmptyTileValue);
                return;
            }

            int value = int.Parse(label.Text);

            label.BackColor = TileStyle.GetColorForValue(value);

            int currentTileSize = boardSizeSettings[currentBoardSize].labelSize;
            float baseFontSize = TileStyle.GetFontSizeForValue(value);

            float fontScaleFactor = (float)currentTileSize / BaseStandardTileSize;
            float scaledFontSize = baseFontSize * fontScaleFactor;

            label.Font = new Font(label.Font.FontFamily, scaledFontSize, FontStyle.Bold, GraphicsUnit.Point, 204);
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

            label.BackColor = TileStyle.GetColorForValue(TileStyle.EmptyTileValue);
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
            bool moved = false;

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
                                    SetCellValue(labelsMap[i, j], (number * 2).ToString());
                                    SetCellValue(labelsMap[i, k], string.Empty);
                                    moved = true;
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
                                SetCellValue(labelsMap[i, j], labelsMap[i, k].Text);
                                SetCellValue(labelsMap[i, k], string.Empty);
                                moved = true;
                                break;
                            }
                        }
                    }
                }
            }

            return moved;
        }

        private bool PressButtonLeft()
        {
            int mapSize = (int)currentBoardSize;
            bool moved = false;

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
                                    SetCellValue(labelsMap[i, j], (number * 2).ToString());
                                    SetCellValue(labelsMap[i, k], string.Empty);
                                    moved = true;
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
                                SetCellValue(labelsMap[i, j], labelsMap[i, k].Text);
                                SetCellValue(labelsMap[i, k], string.Empty);
                                moved = true;
                                break;
                            }
                        }
                    }
                }
            }

            return moved;
        }

        private bool PressButtonUp()
        {
            int mapSize = (int)currentBoardSize;
            bool moved = false;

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
                                    SetCellValue(labelsMap[i, j], (number * 2).ToString());
                                    SetCellValue(labelsMap[k, j], string.Empty);
                                    moved = true;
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
                                SetCellValue(labelsMap[i, j], labelsMap[k, j].Text);
                                SetCellValue(labelsMap[k, j], string.Empty);
                                moved = true;
                                break;
                            }
                        }
                    }
                }
            }

            return moved;
        }

        private bool PressButtonDown()
        {
            int mapSize = (int)currentBoardSize;
            bool moved = false;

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
                                    SetCellValue(labelsMap[i, j], (number * 2).ToString());
                                    SetCellValue(labelsMap[k, j], string.Empty);
                                    moved = true;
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
                                SetCellValue(labelsMap[i, j], labelsMap[k, j].Text);
                                SetCellValue(labelsMap[k, j], string.Empty);
                                moved = true;
                                break;
                            }
                        }
                    }
                }
            }

            return moved;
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
            resultForm.Show(this);
        }
    }
}