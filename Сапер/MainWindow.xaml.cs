using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using HexagonalGridApp.Models;

namespace HexagonalGridApp
{
    public partial class MainWindow : Window
    {
        private const double HexWidth = 50;
        private readonly double HexHeight = Math.Sqrt(3) / 2 * HexWidth;
        private string CurrentDifficulty;

        private HexGrid grid;
        Random random = new Random();
        private Timer timer = new Timer();
        private static ObservableCollection<Record> records;
        private RecordsWindow record = new RecordsWindow(records);
        private int remainingMines;
        private bool isPaused = false;
        private string exeDirectory = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Play_Click(object sender, RoutedEventArgs e)
        {
            var difficultyMenu = new ContextMenu();

            var easyItem = new MenuItem { Header = "Простой" };
            easyItem.Click += (s, ev) => StartGame(10, 10, 10, "Простой");

            var mediumItem = new MenuItem { Header = "Средний" };
            mediumItem.Click += (s, ev) => StartGame(13, 13, 30, "Средний");

            var hardItem = new MenuItem { Header = "Сложный" };
            hardItem.Click += (s, ev) => StartGame(16, 16, 99, "Сложный");

            difficultyMenu.Items.Add(easyItem);
            difficultyMenu.Items.Add(mediumItem);
            difficultyMenu.Items.Add(hardItem);

            difficultyMenu.PlacementTarget = sender as Button;
            difficultyMenu.IsOpen = true;
        }
        private void MenuItem_Click_Menu(object sender, RoutedEventArgs e)
        {
            Storyboard ResetBackgroundToWhite = (Storyboard)this.Resources["ResetBackgroundToWhite"];
            ResetBackgroundToWhite.Begin();
            AboutPage.Visibility = Visibility.Hidden;
            MainMenu.Visibility = Visibility.Visible;
            HexCanvas.Visibility = Visibility.Hidden;
            GameStatusPanel.Visibility = Visibility.Collapsed;
        }

        private void MenuItem_Click_Records(object sender, RoutedEventArgs e)
        {
            RecordsWindow recordsWindow = new RecordsWindow(records);
            recordsWindow.ShowDialog();
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите сбросить таблицу рекордов?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                record.ResetRecords();
                MessageBox.Show("Таблица рекордов успешно сброшена.", "Успех");
            }
        }

        private void MenuItem_Click_About(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Hidden;
            HexCanvas.Visibility = Visibility.Hidden;
            AboutPage.Visibility = Visibility.Visible;
        }
        
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }

        private void PauseGame()
        {
            timer.PauseTimer();
            PauseButton.Content = "Продолжить";
            SetControlsEnabled(false);
        }

        private void ResumeGame()
        {
            timer.ResumeTimer();
            SetControlsEnabled(true);
            PauseButton.Content = "Пауза";
        }

        private void SetControlsEnabled(bool isEnabled)
        {
            // Блокируем или разблокируем все элементы управления
            foreach (var child in MainGrid.Children)
            {
                if (child is UIElement element && element != PauseButton)
                {
                    element.IsEnabled = isEnabled;
                }
            }
        }

        private void MenuItem_Click_Exit(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void StartGame(int width, int height, int mines, string difficulty)
        {
            MainMenu.Visibility = Visibility.Hidden;
            HexCanvas.Visibility = Visibility.Visible;
            GameStatusPanel.Visibility = Visibility.Visible;
            remainingMines = mines;

            CurrentDifficulty = difficulty;
            InitializeGame(width, height, mines);

            timer.StartTimer();
            DispatcherTimer uiTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            uiTimer.Tick += (s, ev) =>
            {
                if (!timer.IsPaused)
                {
                    ElapsedTimeText.Text = timer.Time();
                }
            };
            uiTimer.Start();
        }

        private void InitializeGame(int rows, int columns, int mineCount)
        {
            grid = new HexGrid(rows, columns);
            grid.GenerateMines(mineCount);

            remainingMines = mineCount;
            MinesRemainingText.Text = $"Осталось мин: {remainingMines}";

            DrawHexGrid(rows, columns);
        }

        private void DrawHexGrid(int rows, int cols)
        {
            double width = 50;
            double height = Math.Sqrt(3) * (width / 2);

            HexCanvas.Width = cols * (width * 0.75) + width / 4;
            HexCanvas.Height = rows * height + height / 2;

            HexCanvas.Children.Clear();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    double xOffset = col * (width * 0.75);
                    double yOffset = row * height + (col % 2 == 0 ? 0 : height / 2);

                    var hex = CreateHexagon(width, height);
                    Canvas.SetLeft(hex, xOffset);
                    Canvas.SetTop(hex, yOffset);

                    hex.Tag = grid.Cells[row, col];
                    hex.MouseLeftButtonDown += Hexagon_MouseLeftButtonDown;
                    hex.MouseRightButtonDown += Hexagon_MouseRightButtonDown;

                    HexCanvas.Children.Add(hex);
                }
            }
        }

        private Path CreateHexagon(double width, double height)
        {
            Point[] points = new Point[6];
            double centerX = width / 2;
            double centerY = height / 2;
            double radius = width / 2;

            for (int i = 0; i < 6; i++)
            {
                double angle = Math.PI / 3 * i;
                points[i] = new Point(centerX + radius * Math.Cos(angle), centerY + radius * Math.Sin(angle));
            }

            string hexData = string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                "M{0},{1} L{2},{3} L{4},{5} L{6},{7} L{8},{9} L{10},{11} Z",
                points[0].X, points[0].Y,
                points[1].X, points[1].Y,
                points[2].X, points[2].Y,
                points[3].X, points[3].Y,
                points[4].X, points[4].Y,
                points[5].X, points[5].Y
            );
            string relativePath = "images/begin.jpg";
            string fullPath = System.IO.Path.Combine(exeDirectory, relativePath);

            // Создаем ImageBrush для заливки шестиугольника
            var imageBrush = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(fullPath)),
                Stretch = Stretch.UniformToFill
            };

            return new Path
            {
                Data = Geometry.Parse(hexData),
                Stroke = Brushes.Black,
                Fill = imageBrush, // Используем изображение в качестве заливки
                StrokeThickness = 1
            };
        }

        private void Hexagon_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (isPaused) return;

            if (sender is Path hex)
            {
                var cell = (HexCell)hex.Tag;

                if (cell.IsOpened || cell.IsFlagged) return;

                if (!cell.IsMine)
                {
                    OpenCell(cell);
                }
                else
                {
                    hex.Fill = Brushes.Red;
                    ShowAllMines();
                    timer.StopTimer();
                    OnLose();
                    MessageBox.Show("Вы проиграли!");
                    Storyboard ResetBackgroundToWhite = (Storyboard)this.Resources["ResetBackgroundToWhite"];
                    ResetBackgroundToWhite.Begin();
                    timer = new Timer();
                    MainMenu.Visibility = Visibility.Visible;
                    HexCanvas.Visibility = Visibility.Hidden;
                    GameStatusPanel.Visibility = Visibility.Collapsed;
                }

                if (CheckWinCondition())
                {
                    timer.StopTimer();
                    record.AddRecord(this.CurrentDifficulty, timer.elapsed);
                    OnWin();
                    MessageBox.Show($"Вы выиграли! {timer.Time()}");
                    Storyboard ResetBackgroundToWhite = (Storyboard)this.Resources["ResetBackgroundToWhite"];
                    ResetBackgroundToWhite.Begin();
                    timer = new Timer();
                    MainMenu.Visibility = Visibility.Visible;
                    HexCanvas.Visibility = Visibility.Hidden;
                    GameStatusPanel.Visibility = Visibility.Collapsed;
                }
            }
        }
        private void OpenCell(HexCell cell)
        {
            // Если ячейка уже открыта, выходим
            if (cell.IsOpened) return;

            cell.IsOpened = true;

            // Находим связанный шестиугольник
            var hex = HexCanvas.Children
                .OfType<Path>()
                .FirstOrDefault(p => ((HexCell)p.Tag).Row == cell.Row && ((HexCell)p.Tag).Column == cell.Column);

            if (hex == null) return;
            int randomNumber = random.Next(1, 8);
            string relativePath = $"images/Hex{randomNumber}.jpg";
            string fullPath = System.IO.Path.Combine(exeDirectory, relativePath);
            // Создаем ImageBrush для заливки шестиугольника
            var imageBrush = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(fullPath)),
                Stretch = Stretch.UniformToFill
            };
            // Обновляем цвет ячейки
            hex.Fill = imageBrush;

            // Если вокруг есть мины, отображаем их количество
            if (cell.AdjacentMines > 0 && !cell.IsMine)
            {

                AddTextToHex(hex, cell.AdjacentMines.ToString());
            }
            else
            {
                // Если мин вокруг нет, рекурсивно открываем соседние ячейки
                foreach (var neighbor in grid.GetNeighbors(cell.Row, cell.Column))
                {
                    if (!neighbor.IsOpened && !neighbor.IsFlagged && !neighbor.IsMine)
                    {
                        OpenCell(neighbor);
                    }
                }
            }
        }

        private void OnWin()
        {
            // Запуск анимации выигрыша
            Storyboard winAnimation = (Storyboard)this.Resources["WinAnimation"];
            winAnimation.Begin();
        }

        private void OnLose()
        {
            // Запуск анимации проигрыша
            Storyboard loseAnimation = (Storyboard)this.Resources["LoseAnimation"];
            loseAnimation.Begin();
        }

        private void AddTextToHex(Path hex, string text)
        {
            var cell = (HexCell)hex.Tag;

            // Размер текста
            double fontSize = 23;

            // Фон под текст (прозрачный овал)
            var ellipse = new Ellipse
            {
                Width = fontSize * 2, // Ширина фона
                Height = fontSize * 1.5, // Высота фона
                Fill = new SolidColorBrush(Color.FromArgb(128, 255, 255, 255)), // Полупрозрачный белый цвет
            };

            // Текст
            var textBlock = new TextBlock
            {
                Text = text,
                Foreground = Brushes.Black,
                FontSize = fontSize,
                FontWeight = FontWeights.Bold,
                Effect = new DropShadowEffect
                {
                    Color = Colors.White,
                    BlurRadius = 5,
                    ShadowDepth = 0,
                    Opacity = 0.8
                },
                TextAlignment = TextAlignment.Center
            };

            // Позиции текста и фона
            double x = cell.Column * (HexWidth * 0.75) + HexWidth / 2;
            double y = cell.Row * HexHeight + (cell.Column % 2 == 0 ? 0 : HexHeight / 2) + HexHeight / 2;

            // Устанавливаем позицию фона
            Canvas.SetLeft(ellipse, x - ellipse.Width / 2);
            Canvas.SetTop(ellipse, y - ellipse.Height / 2);

            // Устанавливаем позицию текста
            Canvas.SetLeft(textBlock, x - fontSize / 2);
            Canvas.SetTop(textBlock, y - fontSize / 2);

            // Добавляем фон и текст на Canvas
            HexCanvas.Children.Add(ellipse);
            HexCanvas.Children.Add(textBlock);
        }

        private void Hexagon_MouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (isPaused) return;

            if (sender is Path hex)
            {
                var cell = (HexCell)hex.Tag;

                if (cell.IsOpened) return;

                cell.IsFlagged = !cell.IsFlagged;
                remainingMines += cell.IsFlagged ? -1 : 1;
                MinesRemainingText.Text = $"Осталось мин: {remainingMines}";

                string relativeFlag = "images/flag.jpg";
                string fullPathFlag = System.IO.Path.Combine(exeDirectory, relativeFlag);

                string relativePath = "images/begin.jpg";
                string fullPath = System.IO.Path.Combine(exeDirectory, relativePath);

                // Создаем ImageBrush для заливки шестиугольника
                var beginBrush = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(fullPath)),
                    Stretch = Stretch.UniformToFill
                };
                var flagBrush = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(fullPathFlag))
                };
                hex.Fill = cell.IsFlagged ? flagBrush : beginBrush;
            }
        }

        private void ShowAllMines()
        {
            string relativePath = "images/mine.jpg";
            string fullPath = System.IO.Path.Combine(exeDirectory, relativePath);
            foreach (var child in HexCanvas.Children)
            {
                if (child is Path hex)
                {
                    var cell = (HexCell)hex.Tag;
                    // Если ячейка содержит мину, отображаем картинку
                    if (cell.IsMine)
                    {
                        var imageBrush = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(fullPath))
                        };
                        hex.Fill = imageBrush;
                    }
                }
            }
        }

        private bool CheckWinCondition()
        {
            // Преобразуем двумерный массив в коллекцию
            var cells = grid.Cells.Cast<HexCell>();
            // Проверяем, что все не заминированные ячейки открыты
            return cells.All(cell => cell.IsMine || cell.IsOpened);
        }

    }
}
