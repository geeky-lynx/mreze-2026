using Common;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public class ClientProgram
    {
        static void Main(string[] args)
        {
            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000);
            Player gamer = new('1', "\x1b[32m", 1, 1);
            Player partner = new('2', "\x1b[33m", 9, 1);
            Maze? prevMaze = null;
            clientSocket.Connect(serverEP);
            clientSocket.Blocking = false;

            bool running = true;

            while (running)
            {
                bool isDirty = false;
                if (Console.KeyAvailable)
                {
                    Position? pos = null;
                    var keyInfo = Console.ReadKey(true);
                    if (keyInfo.Key == ConsoleKey.Escape)
                        running = false;
                    else if (keyInfo.Key == ConsoleKey.W)
                        pos = new(gamer.Pos.Row - 1, gamer.Pos.Col);
                    else if (keyInfo.Key == ConsoleKey.A)
                        pos = new(gamer.Pos.Row, gamer.Pos.Col - 1);
                    else if (keyInfo.Key == ConsoleKey.S)
                        pos = new(gamer.Pos.Row + 1, gamer.Pos.Col);
                    else if (keyInfo.Key == ConsoleKey.D)
                        pos = new(gamer.Pos.Row, gamer.Pos.Col + 1);
                    else
                        continue;

                    // Testing for me if things worked
                    // Console.WriteLine($"man on {gamer.Pos.Row}x{gamer.Pos.Col}");
                    // Console.WriteLine($"{pos?.Row}x{pos?.Col}");
                    bool canMove = prevMaze.CanMoveTo(((Position)pos).Row, ((Position)pos).Col);
                    // Console.WriteLine($"can go there: {canMove}");
                    if (canMove)
                    {
                        gamer.Pos = (Position)pos;
                        isDirty = true;
                        // int[] _bytes = [gamer.Pos.Row, gamer.Pos.Col];
                        // byte[] bytes = new byte[_bytes.Length * sizeof(int)];
                        // Buffer.BlockCopy(_bytes, 0, bytes, 0, bytes.Length);
                        // Network.Send(clientSocket, bytes);
                    }
                }

                bool isNetworkAvailable = clientSocket.Poll(10_000, SelectMode.SelectRead);
                if (isNetworkAvailable)
                {
                    try
                    {
                        Maze maze = Maze.FromBytes(Network.Receive(clientSocket));
                        prevMaze = maze;
                        isDirty = true;
                    }
                    catch (SocketException ex)
                    {
                        Console.WriteLine("Server disconnected: " + ex.Message);
                        running = false;
                    }
                }

                if (isDirty)
                {
                    MazeRenderer renderer = new MazeRenderer(prevMaze, gamer, partner);
                    renderer.Render();
                }
            }

            clientSocket.Disconnect(false);
        }
    }
}
