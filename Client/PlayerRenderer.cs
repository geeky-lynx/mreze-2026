using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Client
{
    public class PlayerRenderer
    {
        private GameState _state;

        public PlayerRenderer(GameState state)
        {
            this._state = state;
        }

        public void Render()
        {
            foreach (var group in _state.Players.GroupBy(p => p.Position))
            {
                Console.SetCursorPosition(group.Key.X * 2, group.Key.Y);
                Console.Write(string.Concat(group.Select(p => p.Id)));
            }
        }
    }
}
