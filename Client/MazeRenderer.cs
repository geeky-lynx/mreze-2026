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
            StringBuilder frame = new StringBuilder();

            for (int y = 0; y < _state.ExploredMap.Length; y++)
            {
                for (int x = 0; x < _state.ExploredMap[y].Length; x++)
                {
                    Vector2 position = new Vector2(x, y);
                    string ids = string.Concat(_state?.Players.Where(p => p.Position == position).Select(p => p.Id) ?? []);

                    if (ids.Length == 1)
                    {
                        if (_state.ExploredMap[y][x] == '?')
                        {
                            ids += ' ';
                        }
                        else
                        {
                            ids += _state.ExploredMap[y][x];
                        }
                    }

                    if (ids.Length > 0)
                    {
                        frame.Append(ids.PadRight(2));
                    }
                    else
                    {
                        if (_state.ExploredMap[y][x] == '?')
                        {
                            frame.Append(' ', 2);
                        }
                        else
                        {
                            frame.Append(_state.ExploredMap[y][x], 2);
                        }
                    }
                }

                frame.AppendLine();
            }

            Console.SetCursorPosition(0, 0);
            Console.Write(frame.ToString());
        }
    }
}