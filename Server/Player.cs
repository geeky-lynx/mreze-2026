using System;
using System.Collections.Generic;
using System.Text;
using Common;

namespace Server
{
    class Player
    {
        public int Id { get; init; }
        public Vector2 Position { get; private set; }

        public Player(int id, Vector2 startPos)
        {
            this.Id = id;
            this.Position = startPos;
        }

        public void MoveTo(Vector2 newPos)
        {
            this.Position = newPos;
        }

        public PlayerState GetState() => new PlayerState(Id, Position);
    }
}
