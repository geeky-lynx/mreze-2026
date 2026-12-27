using Common;

namespace Server
{
    class Player
    {
        public int Id { get; init; }
        public Vector2 Position { get; private set; }
        public Direction FacingDirection { get; set; }

        public Player(int id, Vector2 startPos)
        {
            this.Id = id;
            this.Position = startPos;
            this.FacingDirection = Direction.Up;
        }

        public bool MoveTo(Vector2 newPos, Maze maze)
        {
            if (maze.CanMoveTo(newPos))
            {
                this.Position = newPos;
                return true;
            }

            return false;
        }

        public PlayerState GetState() => new PlayerState(Id, Position);
    }
}
