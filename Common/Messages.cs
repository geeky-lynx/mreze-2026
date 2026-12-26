using System;
using System.Collections.Generic;
using System.Text;

namespace Common
{
    public enum Direction { Left, Up, Right, Down };
    public record PlayerState(int id, int x, int y);
    public record GameState(List<PlayerState> players);
}
