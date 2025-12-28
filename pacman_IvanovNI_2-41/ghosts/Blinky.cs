using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace pacman_IvanovNI_2_41.ghosts
{
    public class Blinky : Ghost
    {
        private float normalSpeed;
        private bool isBoosted = false;

        public Blinky(Point start, int cellSize, Maze maze)
            : base(start, cellSize, maze)
        {
            normalSpeed = speed; // сохранить базовую скорость
        }

        protected override Brush GetColor() => Brushes.Red;

        protected override Point GetTargetPosition(Point pacmanPos, Vector pacmanDir)
        {
            TryBoost(); // попытка ускориться каждый раз

            return pacmanPos;
        }

        private void TryBoost()
        {
            Random rnd = new Random();
            if (isBoosted) return;

            if (rnd.Next(100) < 5) // 5% шанс
            {
                isBoosted = true;
                speed *= 1.1f; // увеличить на 10%

                DispatcherTimer timer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(10)
                };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    speed = normalSpeed;
                    isBoosted = false;
                };
                timer.Start();
            }
        }
    }
}

