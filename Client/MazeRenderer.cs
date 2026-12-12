using System;
using Common;

namespace Client
{
    public class MazeRenderer
    {
        private Maze _maze;

        public MazeRenderer(Maze maze)
        {
            this._maze = maze;
        }

        public void Render()
        {
            Console.SetCursorPosition(0, 0);

            for (int row = 0; row < _maze.Rows; row++)
            {
                for (int col = 0; col < _maze.Cols; col++)
                {
                    Console.Write((char)_maze[row, col]);
                }

                Console.WriteLine();
            }
        }
    }
}
