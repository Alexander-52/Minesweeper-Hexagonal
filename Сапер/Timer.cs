using System;
using System.Windows.Threading;

namespace HexagonalGridApp
{
    internal class Timer
    {
        private DispatcherTimer gameTimer;
        private DateTime gameStartTime;
        private DateTime pauseStartTime;  // Время начала паузы
        private TimeSpan pausedDuration;  // Время, прошедшее во время паузы
        public bool IsPaused { get; set; }
        public TimeSpan elapsed { get; set; }

        public Timer()
        {
            pausedDuration = TimeSpan.Zero;
            IsPaused = false;
        }

        public void StartTimer()
        {
            gameStartTime = DateTime.Now;
            gameTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            gameTimer.Tick += UpdateTimer;
            gameTimer.Start();
        }

        public void UpdateTimer(object sender, EventArgs e)
        {
            if (IsPaused)
            {
                return;
            }

            var elapsed = DateTime.Now - gameStartTime - pausedDuration;
        }
        public string Time()
        {
            var elapsed = DateTime.Now - gameStartTime - pausedDuration;
            return $"Время: {elapsed:mm\\:ss}";
        }
        public void StopTimer()
        {
            IsPaused = true;
            elapsed = DateTime.Now - gameStartTime - pausedDuration;
            gameTimer?.Stop();
        }

        public void PauseTimer()
        {
            if (!IsPaused)
            {
                pauseStartTime = DateTime.Now;
                gameTimer.Stop();
                IsPaused = true;
            }
        }

        public void ResumeTimer()
        {
            if (IsPaused)
            {
                pausedDuration += DateTime.Now - pauseStartTime;
                gameTimer.Start();
                IsPaused = false;
            }
        }
    }
}
