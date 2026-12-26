using System;
using Common;

namespace Client
{
    public class MazeRenderer
    {
        private readonly Maze _maze;

        public MazeRenderer(Maze maze)
        {
            _maze = maze;
        }

        public void Render()
        {
            Console.SetCursorPosition(0, 0);

            for (int y = 0; y < _maze.Rows; y++)
            {
                for (int x = 0; x < _maze.Cols; x++)
                {
                    char tile = (char)_maze[new Vector2(x, y)];
                    Console.Write(new string(tile, 2));
                }

                Console.WriteLine();
            }
        }
    }
}