using System.Windows;
using System.Windows.Media;

namespace pacman_IvanovNI_2_41.ghosts
{
    public class Inky : Ghost
    {
        public Inky(Point start, int cellSize, Maze maze) : base(start, cellSize, maze) { }

        protected override Brush GetColor() => Brushes.Cyan;

        protected override Point GetTargetPosition(Point pacmanPos, Vector pacmanDir)
        {
            // Выбирает случайную точку в радиусе 3 клеток от Pac-Man
            Random rnd = new Random();
            int offsetX = rnd.Next(-10, 10);
            int offsetY = rnd.Next(-10, 10);
            return new Point(pacmanPos.X + offsetX, pacmanPos.Y + offsetY);
        }
    }
}