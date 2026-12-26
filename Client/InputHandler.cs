using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client
{
    public static class InputHandler
    {
        public static Direction GetDirection(ConsoleKey key)
        {
            Direction direction = Direction.None;
            switch (key)
            {
                case ConsoleKey.W: direction = Direction.Up; break;
                case ConsoleKey.A: direction = Direction.Left; break;
                case ConsoleKey.S: direction = Direction.Down; break;
                case ConsoleKey.D: direction = Direction.Right; break;
            }

            return direction;
        }
    }
}
