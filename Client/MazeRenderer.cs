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
            StringBuilder frame = new();

            for (int y = 0; y < _maze.Rows; y++)
            {
                for (int x = 0; x < _maze.Cols; x++)
                {
                    Vector2 position = new(x, y);
                    string tile = GetTileAt(position);
                    frame.Append(tile);
                }

                frame.AppendLine();
            }

            Console.SetCursorPosition(0, 0);
            Console.Write(frame.ToString());
        }

        private string GetTileAt(Vector2 position)
        {
            var ids = _state?.Players.Where(p => p.Position == position).Select(p => p.Id) ?? [];
            int idsLen = ids.Count();
            if (idsLen == 1)
            {
                if (ids.First() == 1)
                    return "\x1b[34mP1\x1b[0m"; // Blue P1
                else if (ids.First() == 2)
                    return "\x1b[31mP2\x1b[0m"; // Red P2
            }
            if (idsLen == 2)
            {
                return "\x1b[34m1\x1b[31m2\x1b[0m"; // Blue 1 Red 2
            }
            return _maze[position] switch
            {
                // TileType.Wall => "##",
                // TileType.Wall => "\x1b[47m  \x1b[0m",
                // ░▒▓: Block elements U+2591 - U+2593
                TileType.Wall => "▓▓",
                TileType.Floor => "  ",
                TileType.Spawn => "><",
                TileType.Exit => "\x1b[32m[]\x1b[0m",
                _ => "" // Shouldn't happen, but it's set here so LSP stops complaining
            };
        }
    }
}