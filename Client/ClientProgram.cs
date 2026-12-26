using Common;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace Client
{
    public class ClientProgram
    {
        static void Main(string[] args)
        {
            Maze maze = null;
            MazeRenderer mazeRenderer = new MazeRenderer();
            Console.CursorVisible = false;

            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000);

            Console.WriteLine("Connecting to server...");

            try
            {
                clientSocket.Connect(serverEP);
                clientSocket.Blocking = false;
                Console.WriteLine("Succesfully connected!");
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Could not connect: " + ex.Message);
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Waiting for players...");

            bool running = true;
            while (running)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.Escape)
                    {
                        running = false;
                        break;
                    }

                    Direction direction = InputHandler.GetDirection(key);
                    if (direction != Direction.None)
                    {
                        try
                        {
                            Network.Send(clientSocket, [(byte)MessageType.Move, (byte)direction]);
                        }
                        catch (SocketException ex)
                        {
                            Console.WriteLine("Server disconnected: " + ex.Message);
                            running = false;
                            break;
                        }
                    }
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
                                    maze = Maze.FromBytes(data[1..]);
                                    if (maze == null) break;

                                    mazeRenderer = new MazeRenderer(maze);
                                    mazeRenderer.Render();
                                    break;

                                case MessageType.State:
                                    if (maze == null) break;

                                    GameState state = JsonSerializer.Deserialize<GameState>(data[1..]);
                                    if (state == null) break;

                                    mazeRenderer = new MazeRenderer(maze, state);
                                    mazeRenderer.Render();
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
