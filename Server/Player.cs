using Common;

namespace Server
{
    public class Player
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

        public bool MoveTo(Direction newDirection, int step, Maze maze)
        {
            FacingDirection = newDirection;
            
            Vector2 newPos = Position;
            switch (newDirection)
            {
                case Direction.Up:
                    newPos = new Vector2(Position.X, Position.Y - step);
                    break;
                case Direction.Down:
                    newPos = new Vector2(Position.X, Position.Y + step);
                    break;
                case Direction.Right:
                    newPos = new Vector2(Position.X + step, Position.Y);
                    break;
                case Direction.Left:
                    newPos = new Vector2(Position.X - step, Position.Y);
                    break;
            }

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
