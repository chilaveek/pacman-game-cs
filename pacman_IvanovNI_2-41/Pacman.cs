using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace pacman_IvanovNI_2_41
{
    public class Pacman
    {
        public Point GridPosition { get; private set; }
        public Point PixelPosition { get; private set; }
        public Vector Direction { get; set; } = new Vector(0, 0);

        private bool isVisible = true;
        private Ellipse visual;
        private int cellSize;
        private float speed = 3;
        public Pacman(Point startGridPos, int cellSize)
        {
            GridPosition = startGridPos;
            this.cellSize = cellSize;
            PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);

            visual = new Ellipse
            {
                Width = cellSize * 0.8,
                Height = cellSize * 0.8,
                Fill = Brushes.Yellow,
                Stroke = Brushes.Black
            };
        }

        public void Draw(Canvas canvas)
        {
            if (!canvas.Children.Contains(visual))
                canvas.Children.Add(visual);
            Update(canvas);
        }
        public void Update(Canvas canvas)
        {
            Canvas.SetLeft(visual, PixelPosition.X + cellSize * 0.1);
            Canvas.SetTop(visual, PixelPosition.Y + cellSize * 0.1);
        }
        public void SetVisible(bool visible)
        {
            isVisible = visible;
            if (visible) visual.Fill = Brushes.Yellow;
            else visual.Fill = Brushes.Gray;
        }
        public void Move(Maze maze)
        {
            var target = new Point(GridPosition.X + Direction.X, GridPosition.Y + Direction.Y);
            int tx = (int)target.X;
            int ty = (int)target.Y;

            if (GridPosition.Y == target.Y)
            {
                if (target.X < 0)
                {
                    GridPosition = new Point(maze.Width - 1, GridPosition.Y);
                    PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
                    return;
                }
                else if (target.X >= maze.Width)
                {
                    GridPosition = new Point(0, GridPosition.Y);
                    PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
                    return;
                }
            }

            if (GridPosition == new Point(0, 26))
            {
                GridPosition = new Point(27, 26);
                PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
                return;
            }
            else if (GridPosition == new Point(27, 26))
            {
                GridPosition = new Point(0, 26);
                PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
                return;
            }
            else if (GridPosition == new Point(0, 30))
            {
                GridPosition = new Point(27, 30);
                PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
                return;
            }
            else if (GridPosition == new Point(27, 30))
            {
                GridPosition = new Point(0, 30);
                PixelPosition = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
                return;
            }

            if (ReachedCenter())
            {
                if (tx >= 0 && tx < maze.Width &&
                    ty >= 0 && ty < maze.Height &&
                    maze.Grid[ty, tx] != Maze.WALL)
                {
                    GridPosition = new Point(tx, ty);
                }
            }

            Point targetPixel = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
            PixelPosition = Lerp(PixelPosition, targetPixel, speed);
        }

        private bool ReachedCenter()
        {
            var center = new Point(GridPosition.X * cellSize, GridPosition.Y * cellSize);
            return Math.Abs(PixelPosition.X - center.X) < 1 &&
                   Math.Abs(PixelPosition.Y - center.Y) < 1;
        }
        public void SetSpeed(float newSpeed)
        {
            speed = newSpeed;
        }
        public float GetSpeed() { return speed; }
        private Point Lerp(Point current, Point target, double speed)
        {
            double dx = target.X - current.X;
            double dy = target.Y - current.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist < speed || dist == 0)
                return target;

            return new Point(current.X + dx / dist * speed, current.Y + dy / dist * speed);
        }
    }
}
