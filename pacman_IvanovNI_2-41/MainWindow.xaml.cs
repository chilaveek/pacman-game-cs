using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using pacman_IvanovNI_2_41.buffs;
using pacman_IvanovNI_2_41.ghosts;

namespace pacman_IvanovNI_2_41
{
    public partial class MainWindow : Window
    {
        // === ПОЛЯ ===
        private Maze maze;
        private Pacman pacman;
        private List<Ghost> ghosts = new();
        private UserData userData = new UserData();

        private DispatcherTimer gameLoopTimer;
        private DispatcherTimer survivalScoreTimer;
        private DispatcherTimer statsSaveTimer;
        private DispatcherTimer ghostModeTimer;
        private DispatcherTimer globalPlayTimer;

        private bool isSurvivalMode = false;
        private bool isPaused = false;
        private bool isInvincible = false;
        private bool canEatGhost = false;

        private int score = 0;
        private int scoreMultiplier = 1;
        private int highScore = 0;
        private int playTimeSeconds = 0;

        private readonly DispatcherTimer _timer;
        private readonly string[] _imagePaths = {
            "images/anim1.png",
            "images/anim2.png",
            "images/anim3.png"
        };
        private int _currentImageIndex = 0;
        private string userDataFile = "userdata.txt";

        // === ИНИЦИАЛИЗАЦИЯ И НАСТРОЙКА ===

        public MainWindow()
        {
            InitializeComponent();
            maze = new Maze();

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(0.2) };
            _timer.Tick += Timer_Tick;
            LoadCurrentImage();
            _timer.Start();

            userData.Load();
            StartGlobalPlayTimer();
        }
        private void StartGlobalPlayTimer()
        {
            globalPlayTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };

            globalPlayTimer.Tick += (s, e) =>
            {
                userData.PlayTimeSeconds += 60;
                userData.Save();
            };

            globalPlayTimer.Start();
        }
        private void LoadCurrentImage()
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(_imagePaths[_currentImageIndex], UriKind.RelativeOrAbsolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                SlideImage.Source = bitmap;
                pauseSlideImage.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _currentImageIndex = (_currentImageIndex + 1) % _imagePaths.Length;
            LoadCurrentImage();
        }
        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (pauseMenuGrid.Visibility == Visibility.Visible)
                {
                    pauseMenuGrid.Visibility = Visibility.Collapsed;
                    isPaused = false;
                    gameLoopTimer.Start();

                    if (isSurvivalMode)
                        survivalScoreTimer?.Start();
                }
                else
                {
                    pauseMenuGrid.Visibility = Visibility.Visible;
                    isPaused = true;
                    gameLoopTimer.Stop();

                    if (isSurvivalMode)
                        survivalScoreTimer?.Stop();
                }
                return;
            }

            if (isPaused) return;

            switch (e.Key)
            {
                case Key.W:
                case Key.Up:
                    pacman.Direction = new Vector(0, -1); break;
                case Key.S:
                case Key.Down:
                    pacman.Direction = new Vector(0, 1); break;
                case Key.A:
                case Key.Left:
                    pacman.Direction = new Vector(-1, 0); break;
                case Key.D:
                case Key.Right:
                    pacman.Direction = new Vector(1, 0); break;
            }
        }

        private void StartGame(bool survivalMode)
        {
            window.Title = "Pacman: беги, пакман! БЕГИИИИИ!";
            isSurvivalMode = survivalMode;
            isPaused = false;
            isInvincible = false;
            canEatGhost = false;
            score = 0;
            scoreMultiplier = 1;
            UpdateScoreDisplay();
            ghosts.Clear();
            gameCanvas.Children.Clear();
            maze.GenerateStandardMaze();
            maze.Draw(gameCanvas);

            pacman = new Pacman(maze.GetPacmanStartPosition(), maze.CellSize);
            pacman.Draw(gameCanvas);

            var ghostPositions = maze.GetGhostsStartPositions();
            ghosts.Add(new Blinky(ghostPositions[0], maze.CellSize, maze));
            ghosts.Add(new Pinky(ghostPositions[1], maze.CellSize, maze));
            ghosts.Add(new Inky(ghostPositions[2], maze.CellSize, maze));
            ghosts.Add(new Clyde(ghostPositions[3], maze.CellSize, maze));

            foreach (var g in ghosts)
                g.Draw(gameCanvas);

            this.KeyDown -= MainWindow_KeyDown;
            this.KeyDown += MainWindow_KeyDown;

            if (isSurvivalMode)
            {
                survivalScoreTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                survivalScoreTimer.Tick += (s, e) =>
                {
                    score += 1 * scoreMultiplier;
                    playTimeSeconds++;
                    userData.Save();
                    UpdateScoreDisplay();
                };
                survivalScoreTimer.Start();
            }

            gameLoopTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16.67) };
            gameLoopTimer.Tick += GameLoop;
            gameLoopTimer.Start();

            foreach (var g in ghosts)
                g.SetMode(GhostMode.Scatter);

            ghostModeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(7) };
            ghostModeTimer.Tick += (s, e) =>
            {
                foreach (var g in ghosts)
                    g.SetMode(GhostMode.Chase);
                ghostModeTimer.Stop();
            };
            ghostModeTimer.Start();
        }

        protected override void OnClosed(EventArgs e)
        {
            gameLoopTimer?.Stop();
            survivalScoreTimer?.Stop();
            statsSaveTimer?.Stop();
            userData.Save();
            base.OnClosed(e);
        }
        private bool AllDotsCollected()
        {
            for (int y = 0; y < maze.Height; y++)
            {
                for (int x = 0; x < maze.Width; x++)
                {
                    int cell = maze.Grid[y, x];
                    if (cell == Maze.DOT || cell == Maze.POWER_PELLET)
                        return false;
                }
            }
            return true;
        }
 
        // === ИГРОВОЙ ЦИКЛ ===

        private void GameLoop(object sender, EventArgs e)
        {
            pacman.Move(maze);
            pacman.Update(gameCanvas);

            foreach (var ghost in ghosts)
            {
                if (GhostReachedTarget(ghost))
                    ghost.MoveSmart(pacman.GridPosition, pacman.Direction);

                ghost.Move();
                ghost.Update(gameCanvas);
            }

            HandleItemCollection();

            foreach (var ghost in ghosts)
            {
                if ((int)ghost.GridPosition.X == (int)pacman.GridPosition.X &&
                    (int)ghost.GridPosition.Y == (int)pacman.GridPosition.Y)
                {
                    if (!isInvincible)
                    {
                        gameLoopTimer.Stop();
                        survivalScoreTimer?.Stop();
                        gameGrid.Visibility = Visibility.Collapsed;

                        // Обновление общего времени
                        userData.PlayTimeSeconds += playTimeSeconds;

                        // Обновление достижений при выживании
                        if (isSurvivalMode)
                        {
                            if (playTimeSeconds > userData.BestSurvivalTime)
                                userData.BestSurvivalTime = playTimeSeconds;

                            if (score > userData.BestSurvivalScore)
                                userData.BestSurvivalScore = score;
                        }

                        userData.Save();

                        gameOverMessageText.Text = "Пакмен пойман!";
                        window.Title = "Pacman: ну как же так?!";
                        finalScoreText.Text = $"Ваш счёт: {score}";
                        gameOverGrid.Visibility = Visibility.Visible;
                        return;
                    }

                }
            }
        }


        private bool GhostReachedTarget(Ghost ghost)
        {
            var target = new Point(ghost.GridPosition.X * maze.CellSize, ghost.GridPosition.Y * maze.CellSize);
            return (ghost.PixelPosition - target).Length < 1;
        }

        // === УПРАВЛЕНИЕ ПЕРСОНАЖАМИ И ОБЪЕКТАМИ ===

        private void HandleItemCollection()
        {
            int x = (int)pacman.GridPosition.X;
            int y = (int)pacman.GridPosition.Y;
            int cell = maze.Grid[y, x];

            if (cell == Maze.DOT || cell == Maze.BUFF || cell == Maze.POWER_PELLET)
            {
                maze.Grid[y, x] = Maze.EMPTY;
                RemoveItemVisual(x, y, cell);

                if (isSurvivalMode)
                    StartRespawnTimer(x, y, cell);

                switch (cell)
                {
                    case Maze.DOT:
                        score += 10 * scoreMultiplier;
                        break;
                    case Maze.POWER_PELLET:
                        score += 100 * scoreMultiplier;
                        break;
                    case Maze.BUFF:
                        ApplyRandomBuff();
                        break;
                }

                UpdateScoreDisplay();
            }

            // Проверка на победу
            if (!isSurvivalMode && AllDotsCollected())
            {
                gameLoopTimer.Stop();
                survivalScoreTimer?.Stop();
                gameGrid.Visibility = Visibility.Collapsed;

                // Учёт общего времени игры
                userData.PlayTimeSeconds += playTimeSeconds;

                // Обновление достижений
                if (userData.BestStandardTime == 0 || playTimeSeconds < userData.BestStandardTime)
                    userData.BestStandardTime = playTimeSeconds;

                if (score > userData.BestStandardScore)
                    userData.BestStandardScore = score;

                userData.Save();

                gameOverMessageText.Text = "Поздравляем! Вы победили!";
                finalScoreText.Text = $"Ваш счёт: {score}";
                window.Title = "Pacman: троекратное ура!";
                gameOverGrid.Visibility = Visibility.Visible;
            }
        }


        private void RemoveItemVisual(int x, int y, int type)
        {
            double size = type == Maze.DOT ? maze.CellSize / 4.0 : maze.CellSize / 2.0;
            double cx = x * maze.CellSize + maze.CellSize / 2.0;
            double cy = y * maze.CellSize + maze.CellSize / 2.0;

            UIElement found = null;
            foreach (UIElement el in gameCanvas.Children)
            {
                if (el is Ellipse e &&
                    Math.Abs(Canvas.GetLeft(e) + e.Width / 2 - cx) < 1 &&
                    Math.Abs(Canvas.GetTop(e) + e.Height / 2 - cy) < 1 &&
                    Math.Abs(e.Width - size) < 1)
                {
                    found = e;
                    break;
                }
            }

            if (found != null)
                gameCanvas.Children.Remove(found);
        }

        private void StartRespawnTimer(int x, int y, int itemType)
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            timer.Tick += (s, e) =>
            {
                maze.Grid[y, x] = itemType;
                var el = maze.CreateMazeElement(itemType, x, y);
                gameCanvas.Children.Add(el);
                (s as DispatcherTimer).Stop();
            };
            timer.Start();
        }

        // === БАФФЫ И ЭФФЕКТЫ ===

        private void ApplyRandomBuff()
        {
            Buff buff = BuffGenerator.GetRandomBuff();
            buff.Apply(this);
        }

        public void ShowBuffText(string buffName)
        {
            buffTextBlock.Text = $"Бафф активирован: {buffName}";
            buffTextBlock.Visibility = Visibility.Visible;

            DispatcherTimer hideTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            hideTimer.Tick += (s, e) =>
            {
                hideTimer.Stop();
                buffTextBlock.Visibility = Visibility.Collapsed;
            };
            hideTimer.Start();
        }

        public void ActivateInvincibility()
        {
            isInvincible = true;
            pacman.SetVisible(false);

            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                pacman.SetVisible(true);
                isInvincible = false;
            };
            timer.Start();
        }

        public float GetPacmanSpeed() { return pacman.GetSpeed();  }
        public void SetScoreMultiplier(int multiplier)
        {
            scoreMultiplier = multiplier;
        }
        public int GetScoreMultiplier()
        {
            return scoreMultiplier;
        }
        public void SetPacmanSpeed(float newSpeed)
        {
            pacman.SetSpeed(newSpeed);
        }

        // === ИНТЕРФЕЙС ===

        private void UpdateScoreDisplay()
        {
            scoreTextBlock.Text = $"Счёт: {score}";
        }

        // === ОБРАБОТЧИКИ КНОПОК ===

        private void standartPlayBtn_Click(object sender, RoutedEventArgs e)
        {
            mainMenuGrid.Visibility = Visibility.Collapsed;
            gameGrid.Visibility = Visibility.Visible;
            StartGame(false);
        }

        private void survivalBtn_Click(object sender, RoutedEventArgs e)
        {
            mainMenuGrid.Visibility = Visibility.Collapsed;
            gameGrid.Visibility = Visibility.Visible;
            StartGame(true);
        }

        private void playBtn_Click(object sender, RoutedEventArgs e)
        {
            window.Title = "Pacman: выбери режим!";
            mainMenuGrid.Visibility = Visibility.Collapsed;
            gameModeGrid.Visibility = Visibility.Visible;
        }

        private void infoBtn_Click(object sender, RoutedEventArgs e)
        {
            window.Title = "Pacman: информация о создателе";
            infoStatsPanel.Visibility = Visibility.Visible;
            mainMenuGrid.Visibility = Visibility.Collapsed;

            infoStandardScore.Text = $"Рекорд в стандартном режиме: {userData.BestStandardScore} очков";
            infoStandardTime.Text = $"Лучшее время прохождения: {UserData.FormatTime(userData.BestStandardTime)}";
            infoSurvivalScore.Text = $"Рекорд в выживании: {userData.BestSurvivalScore} очков";
            infoSurvivalTime.Text = $"Время выживания: {UserData.FormatTime(userData.BestSurvivalTime)}";
            infoPlayTime.Text = $"Общее время игры: {userData.PlayTimeSeconds / 60} мин.";
        }

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            window.Title = "Pacman: чем займёмся сегодня?";
            mainMenuGrid.Visibility = Visibility.Visible;
            infoStatsPanel.Visibility = Visibility.Collapsed;
            gameModeGrid.Visibility = Visibility.Collapsed;
            gameOverGrid.Visibility = Visibility.Collapsed;
        }

        private void exitBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ResumeButton_Click(object sender, RoutedEventArgs e)
        {
            pauseMenuGrid.Visibility = Visibility.Collapsed;
            isPaused = false;
            gameLoopTimer?.Start();
        }

        private void ExitToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            gameLoopTimer?.Stop();
            survivalScoreTimer?.Stop();
            statsSaveTimer?.Stop();
            gameModeGrid.Visibility = Visibility.Collapsed;
            infoStatsPanel.Visibility = Visibility.Collapsed;
            gameOverGrid.Visibility = Visibility.Collapsed;
            pauseMenuGrid.Visibility = Visibility.Collapsed;
            gameGrid.Visibility = Visibility.Collapsed;

            mainMenuGrid.Visibility = Visibility.Visible;
            window.Title = "Pacman: чем займёмся сегодня?";
        }

        private void BackToMenuNew_Click(object sender, RoutedEventArgs e)
        {
            gameModeGrid.Visibility = Visibility.Collapsed;
            infoStatsPanel.Visibility = Visibility.Collapsed;
            gameOverGrid.Visibility = Visibility.Collapsed;
            pauseMenuGrid.Visibility = Visibility.Collapsed;
            gameGrid.Visibility = Visibility.Collapsed;
            infoGameModeGrid.Visibility = Visibility.Collapsed;

            mainMenuGrid.Visibility = Visibility.Visible;
            window.Title = "Pacman: чем займёмся сегодня?";
        }
        private void infoGameModeBtn_Click(object sender, RoutedEventArgs e)
        {
            gameModeGrid.Visibility = Visibility.Collapsed;
            infoStatsPanel.Visibility = Visibility.Collapsed;
            gameOverGrid.Visibility = Visibility.Collapsed;
            pauseMenuGrid.Visibility = Visibility.Collapsed;
            gameGrid.Visibility = Visibility.Collapsed;
            infoGameModeGrid.Visibility = Visibility.Visible;
        }
    }
}
