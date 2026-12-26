using System;
using System.Collections.Generic;
using System.Text;

namespace Common
{
    public enum MessageType : byte { Maze, State, ServerFull }
    public enum Direction { Left, Up, Right, Down };
    public record PlayerState(int Id, Vector2 Position);
    public record GameState(List<PlayerState> Players);
}
