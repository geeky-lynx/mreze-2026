using Common;
using System;
using System.Linq;
using System.Text;

namespace Client
{
    public class MazeRenderer
    {
        private readonly Maze _maze;
        private readonly GameState _state;

        public MazeRenderer(Maze maze = null, GameState state = null)
        {
            _maze = maze;
            _state = state;
        }

        public void Render()
        {
            StringBuilder frame = new StringBuilder();

            for (int y = 0; y < _maze.Rows; y++)
            {
                for (int x = 0; x < _maze.Cols; x++)
                {
                    Vector2 position = new Vector2(x, y);
                    string ids = string.Concat(_state?.Players.Where(p => p.Position == position).Select(p => p.Id) ?? []);

                    if (ids.Length == 1)
                    {
                        ids += (char)_maze[position];
                    }

                    if (ids.Length > 0)
                    {
                        frame.Append(ids.PadRight(2));
                    }
                    else
                    {
                        frame.Append((char)_maze[position], 2);
                    }
                }

                frame.AppendLine();
            }

            Console.SetCursorPosition(0, 0);
            Console.Write(frame.ToString());
        }
    }
}