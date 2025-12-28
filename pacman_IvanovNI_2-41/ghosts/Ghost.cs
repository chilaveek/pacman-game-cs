using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace pacman_IvanovNI_2_41.ghosts
{
    public abstract class Ghost
    {
        public Point GridPosition { get; protected set; }
        public Point PixelPosition { get; protected set; }
        public Ellipse Visual { get; private set; }
        public Vector Direction { get; protected set; } = new Vector(0, 0);

        protected int cellSize;
        protected float speed = 2;
        protected GhostMode mode = GhostMode.Scatter;
        protected Maze maze;

        private bool isInHouse = true;

        protected Ghost(Point start, int cellSize, Maze maze)
        {
            GridPosition = start;
            this.cellSize = cellSize;
            this.maze = maze;
            PixelPosition = new Point(start.X * cellSize, start.Y * cellSize);

            Visual = new Ellipse
            {
                Width = cellSize * 0.8,
                Height = cellSize * 0.8,
                Fill = GetColor(),
                Stroke = Brushes.Black
            };
        }

        public void SetMode(GhostMode newMode) => mode = newMode;

        public void Draw(Canvas canvas)
        {
            if (!canvas.Children.Contains(Visual))
                canvas.Children.Add(Visual);
            Update(canvas);
        }

        public void Update(Canvas canvas)
        {
            Canvas.SetLeft(Visual, PixelPosition.X + cellSize * 0.1);
            Canvas.SetTop(Visual, PixelPosition.Y + cellSize * 0.1);
        }

        public void Move()
        {
            var targetPixel = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
            PixelPosition = Lerp(PixelPosition, targetPixel, speed);
        }

        public void MoveSmart(Point pacmanPos, Vector pacmanDir)
        {
            if (!ReachedCenter()) return;

            if (isInHouse)
            {
                int aboveX = (int)GridPosition.X;
                int aboveY = (int)GridPosition.Y - 1;

                if (aboveY >= 0 && maze.Grid[aboveY, aboveX] != Maze.WALL)
                {
                    Direction = new Vector(0, -1);
                    GridPosition = new Point(aboveX, aboveY);
                }

                if (aboveY < 13)
                    isInHouse = false;

                return;
            }

            Point target = GetTargetPosition(pacmanPos, pacmanDir);

            Vector[] directions = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
            double minDist = double.MaxValue;
            Vector bestDir = new(0, 0);

            Vector oppositeDir = new Vector(-Direction.X, -Direction.Y);

            foreach (var dir in directions)
            {
                // избегаем разворота назад, если есть выбор
                if (dir == oppositeDir) continue;

                int nx = (int)(GridPosition.X + dir.X);
                int ny = (int)(GridPosition.Y + dir.Y);

                if (!maze.IsAccessible(nx, ny)) continue;

                double dist = Distance(new Point(nx, ny), target);
                if (dist < minDist)
                {
                    minDist = dist;
                    bestDir = dir;
                }
            }

            // если нет другого выхода, разрешаем разворот назад
            if (bestDir == new Vector(0, 0))
            {
                int nx = (int)(GridPosition.X + oppositeDir.X);
                int ny = (int)(GridPosition.Y + oppositeDir.Y);
                if (maze.IsAccessible(nx, ny))
                    bestDir = oppositeDir;
            }

            Direction = bestDir;
            GridPosition = new Point(GridPosition.X + bestDir.X, GridPosition.Y + bestDir.Y);
        }


        protected bool ReachedCenter()
        {
            var center = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
            return Math.Abs(PixelPosition.X - center.X) < 1 &&
                   Math.Abs(PixelPosition.Y - center.Y) < 1;
        }

        protected Point Lerp(Point current, Point target, double speed)
        {
            double dx = target.X - current.X;
            double dy = target.Y - current.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist < speed || dist == 0) return target;

            return new Point(current.X + dx / dist * speed, current.Y + dy / dist * speed);
        }

        protected double Distance(Point a, Point b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        protected Point GetRandomTarget()
        {
            Random rnd = new Random();
            return new Point(rnd.Next(maze.Width), rnd.Next(maze.Height));
        }

        protected abstract Brush GetColor();
        protected abstract Point GetTargetPosition(Point pacmanPos, Vector pacmanDir);
    }
}
