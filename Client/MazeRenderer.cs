using Common;
using System;
using System.Linq;
using System.Text;

namespace Client
{
    public class MazeRenderer
    {
        private readonly GameState _state;

        public MazeRenderer(GameState state = null)
        {
            _state = state;
        }

        public void Render()
        {
            if (_state is null) return;

            StringBuilder frame = new();

            for (int y = 0; y < _state.ExploredMap.Length; y++)
            {
                for (int x = 0; x < _state.ExploredMap[y].Length; x++)
                {
                    Vector2 position = new(x, y);
                    frame.Append(GetTileAt(position, _state.ExploredMap[y][x]));
                }

                frame.AppendLine();
            }

            Console.SetCursorPosition(0, 0);
            Console.Write(frame.ToString());
        }

        private string GetTileAt(Vector2 position, char tile)
        {
            var ids = _state.Players
                .Where(p => p.Position == position)
                .Select(p => p.Id)
                .ToList();

            if (ids.Count == 1)
            {
                if (ids[0] == 1)
                    return "\x1b[34mP1\x1b[0m"; // Blue P1
                if (ids[0] == 2)
                    return "\x1b[31mP2\x1b[0m"; // Red P2
            }
            else if (ids.Count == 2)
            {
                return "\x1b[34m1\x1b[31m2\x1b[0m"; // Blue 1 Red 2
            }

            return tile switch
            {
                // "#" => "##",
                // "#" => "\x1b[47m  \x1b[0m",
                // ░▒▓: Block elements U+2591 - U+2593

                '?' => "  ",                 // Undiscovered
                '#' => "▓▓",                 // Wall
                ' ' or '.' => "  ",          // Floor
                'S' => "><",                 // Spawn
                'E' => "\x1b[32m[]\x1b[0m",  // Exit
                _ => ""                      // Shouldn't happen, but it's set here so LSP stops complaining
            };
        }
    }
}