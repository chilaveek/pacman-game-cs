using System.Windows;
using System.Windows.Media;

namespace pacman_IvanovNI_2_41.ghosts
{
    public class Pinky : Ghost
    {
        public Pinky(Point start, int cellSize, Maze maze) : base(start, cellSize, maze) { }

        protected override Brush GetColor() => Brushes.Pink;

        protected override Point GetTargetPosition(Point pacmanPos, Vector pacmanDir)
        {
            // Предугадывает движение, но с небольшой погрешностью
            Point target = new Point(
                pacmanPos.X + pacmanDir.X * 4,
                pacmanPos.Y + pacmanDir.Y * 4
            );

            // Смещение в случайную сторону — уменьшает точность
            Random rnd = new Random();
            int offsetX = rnd.Next(-5, 5); // -1, 0 или 1
            int offsetY = rnd.Next(-5, 5);

            return new Point(target.X + offsetX, target.Y + offsetY);
        }
    }
}