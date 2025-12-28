using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace pacman_IvanovNI_2_41
{
    public class Maze
    {
        public const int EMPTY = 0;
        public const int WALL = 1;
        public const int DOT = 2;
        public const int POWER_PELLET = 3;
        public const int PACMAN_START = 4;
        public const int GHOST_START = 5;
        public const int BUFF = 6;
        public int[,] Grid { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int CellSize { get; private set; }

        public Maze(int width = 28, int height = 31, int cellSize = 20)
        {
            Width = width;
            Height = height;
            CellSize = cellSize;
            Grid = new int[height, width];
        }

        public void GenerateStandardMaze()
        {
            Grid = new int[31, 28]
            {
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}, //1
        {1,2,2,2,2,2,2,2,2,2,2,2,2,1,1,2,2,2,2,2,2,2,2,2,2,2,2,1}, //2
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},//3
        {1,3,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,3,1},//4
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},//5
        {1,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,6,2,2,2,2,1},//6
        {1,2,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,2,1},//7
        {1,2,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,2,1},//8
        {1,2,2,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,2,2,1},//9
        {1,1,1,1,1,1,2,1,1,1,1,1,0,1,1,0,1,1,1,1,1,2,1,1,1,1,1,1},//10
        {0,0,0,0,0,1,2,1,1,1,1,1,0,1,1,0,1,1,1,1,1,2,1,0,0,0,0,0},//11
        {0,0,0,0,0,1,2,1,1,0,0,0,0,0,0,0,0,0,0,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,6,1,1,5,1,1,1,5,5,1,1,1,5,1,1,2,1,0,0,0,0,0},
        {1,1,1,1,1,1,2,1,1,0,1,0,0,0,0,0,0,1,0,1,1,2,1,1,1,1,1,1},
        {4,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,4},
        {1,1,1,1,1,1,2,1,1,0,1,0,0,0,0,0,0,1,0,1,1,2,1,1,1,1,1,1},
        {0,0,0,0,0,1,2,1,1,0,1,1,1,0,0,1,1,1,0,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,2,1,1,0,0,0,0,0,0,0,0,0,0,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,2,1,1,0,1,1,1,1,1,1,1,1,0,1,1,2,1,0,0,0,0,0},
        {1,1,1,1,1,1,2,1,1,0,1,1,1,1,1,1,1,1,0,1,1,2,1,1,1,1,1,1},
        {1,2,2,2,2,2,2,2,2,2,2,2,2,1,1,2,2,2,2,2,2,2,2,2,2,2,2,1},
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},
        {1,3,2,2,1,1,2,2,2,2,2,2,2,0,0,2,2,2,2,2,2,2,1,1,2,2,3,1},
        {1,1,1,2,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,2,1,1,1},
        {1,1,1,2,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,2,1,1,1},
        {1,6,2,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,2,2,1},
        {1,2,1,1,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,1,1,2,1},
        {1,2,1,1,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,1,1,2,1},
        {1,2,2,2,2,2,2,2,2,2,2,2,2,2,2,6,2,2,2,2,2,2,2,2,2,2,2,1},
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };
        }

        public bool IsWall(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Grid.GetLength(0) || y >= Grid.GetLength(1))
                return true; // Вне границ — считаем стеной

            return Grid[x, y] == 1;
        }
        public void Draw(Canvas canvas)
        {
            canvas.Children.Clear();

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    var element = CreateMazeElement(Grid[y, x], x, y);
                    if (element != null)
                    {
                        canvas.Children.Add(element);
                    }
                }
            }
        }

        public FrameworkElement CreateMazeElement(int cellType, int cellX, int cellY)
        {
            FrameworkElement element = null;

            switch (cellType)
            {
                case WALL:
                    element = new Rectangle
                    {
                        Width = CellSize,
                        Height = CellSize,
                        Fill = Brushes.Blue,
                        Stroke = Brushes.Black
                    };
                    Canvas.SetLeft(element, cellX * CellSize);
                    Canvas.SetTop(element, cellY * CellSize);
                    break;

                case DOT:
                    element = new Ellipse
                    {
                        Width = CellSize / 4.0,
                        Height = CellSize / 4.0,
                        Fill = Brushes.White
                    };
                    Canvas.SetLeft(element, cellX * CellSize + CellSize / 2.0 - element.Width / 2);
                    Canvas.SetTop(element, cellY * CellSize + CellSize / 2.0 - element.Height / 2);
                    break;

                case POWER_PELLET:
                    element = new Ellipse
                    {
                        Width = CellSize / 2.0,
                        Height = CellSize / 2.0,
                        Fill = Brushes.White
                    };
                    Canvas.SetLeft(element, cellX * CellSize + CellSize / 2.0 - element.Width / 2);
                    Canvas.SetTop(element, cellY * CellSize + CellSize / 2.0 - element.Height / 2);
                    break;

                case BUFF:
                    element = new Ellipse
                    {
                        Width = CellSize / 2.0,
                        Height = CellSize / 2.0,
                        Fill = Brushes.GreenYellow
                    };
                    Canvas.SetLeft(element, cellX * CellSize + CellSize / 2.0 - element.Width / 2);
                    Canvas.SetTop(element, cellY * CellSize + CellSize / 2.0 - element.Height / 2);
                    break;

            }

            return element;
        }

        public Point GetPacmanStartPosition()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Grid[y, x] == PACMAN_START)
                        return new Point(x, y);
                }
            }
            return new Point(1, 1);
        }

        public Point[] GetGhostsStartPositions()
        {
            var positions = new List<Point>();
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Grid[y, x] == GHOST_START)
                        positions.Add(new Point(x, y));
                }
            }
            return positions.ToArray();
        }
        public bool IsAccessible(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return false;

            return Grid[y, x] != WALL;
        }
    }
}
