using Common;
using System;

namespace Client
{
    internal class ClientProgram
    {
        static void Main(string[] args)
        {
            Maze maze = null;
            if (maze == null) return;

            MazeRenderer renderer = new MazeRenderer(maze);
            renderer.Render();
        }
    }
}
