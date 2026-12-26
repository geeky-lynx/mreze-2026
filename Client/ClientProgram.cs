using Common;
using System;
using System.Diagnostics;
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
                        byte[] data = Network.Receive(clientSocket);
                        if (data == null || data.Length == 0)
                        {
                            Console.WriteLine("Server disconnected.");
                            running = false;
                        }
                        else
                        {
                            switch ((MessageType)data[0])
                            {
                                case MessageType.Maze:
                                    Maze maze = Maze.FromBytes(data[1..]);
                                    if (maze != null)
                                    {
                                        MazeRenderer renderer = new MazeRenderer(maze);
                                        renderer.Render();
                                    }
                                    break;

                                case MessageType.ServerFull:
                                    Console.WriteLine("Server is full!\n");
                                    running = false;
                                    break;
                            }
                        }
                    }
                    catch (SocketException ex)
                    {
                        Console.WriteLine("Server disconnected: " + ex.Message);
                        running = false;
                    }
                }
            }

            Console.Write("Game stopped [Enter]");
            Console.ReadLine();
            clientSocket.Close();
        }
    }
}
