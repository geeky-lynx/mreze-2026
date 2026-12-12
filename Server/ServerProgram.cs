using Common;
using System;

namespace Server
{
    internal class ServerProgram
    {
        static void Main(string[] args)
        {
            Maze maze = Maze.Load("maze.txt");
            if (maze == null) return;

            Console.WriteLine("Server Stopped");
        }
    }
}
