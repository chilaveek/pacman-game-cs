using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace pacman_IvanovNI_2_41.ghosts
{
    public class Clyde : Ghost
    {
        public Clyde(Point start, int cellSize, Maze maze) : base(start, cellSize, maze) { speed *= 0.8f; }
        protected override Brush GetColor() => Brushes.Orange;

        protected override Point GetTargetPosition(Point pacmanPos, Vector pacmanDir)
        {
            double dist = Distance(GridPosition, pacmanPos);
            Random rnd = new Random();

            if (rnd.Next(100) < 10)
            {
                Point? teleport = GetRandomFarCell(pacmanPos, minDistance: 1);
                if (teleport.HasValue)
                {
                    GridPosition = teleport.Value;
                    PixelPosition = new Point(teleport.Value.X * cellSize, teleport.Value.Y * cellSize);
                }
            }

            // Стандартное поведение
            if (dist < 8)
                return new Point(0, maze.Height - 1);
            else
                return pacmanPos;
        }

        private Point GetRandomFarCell(Point pacmanPos, double minDistance)
        {
            List<Point> candidates = new List<Point>();
            for (int y = 0; y < maze.Height; y++)
            {
                for (int x = 5; x < maze.Width - 5; x++)
                {
                    if (!maze.IsAccessible(x, y))
                        continue;

                    Point p = new Point(x, y);
                    if (Distance(p, pacmanPos) >= minDistance)
                        candidates.Add(p);
                }
            }

            Random rnd = new Random();
            return candidates[rnd.Next(candidates.Count)];
        }
    }
}