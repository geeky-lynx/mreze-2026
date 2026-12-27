using System.Collections.Generic;

namespace Common
{
    public enum MessageType : byte { Move, State, ServerFull }
    public enum Direction { None, Left, Up, Right, Down };
    public record PlayerState(int Id, Vector2 Position);
    public record GameState(List<PlayerState> Players, string[] ExploredMap);
}
