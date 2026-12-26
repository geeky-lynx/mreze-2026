using Common;
using System;
using System.Collections.Generic;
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
            foreach (PlayerState player in _state.Players) 
            {
                Console.SetCursorPosition(player.Position.X, player.Position.Y);
                Console.Write(player.Id);
            }
        }
    }
}
