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
            clientSocket.Connect(serverEP);
            clientSocket.Blocking = false;

            bool running = true;

            while (running)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
                {
                    running = false;
                }

                if (clientSocket.Poll(10_000, SelectMode.SelectRead))
                {
                    try
                    {
                        Maze maze = Maze.FromBytes(Network.Receive(clientSocket));
                        MazeRenderer renderer = new MazeRenderer(maze);
                        renderer.Render();
                    }
                    catch (SocketException ex)
                    {
                        Console.WriteLine("Server disconnected: " + ex.Message);
                        running = false;
                    }
                }
            }

            clientSocket.Disconnect(false);
        }
    }
}
