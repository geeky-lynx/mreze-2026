using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace Server
{
    public class ServerProgram
    {
        private const int MAX_PLAYERS = 2;

        static void Main(string[] args)
        {
            // Load whole Maze
            Maze maze = Maze.Load("maze.txt");
            if (maze == null) return;

            // Load Spawns
            Vector2[] spawns = new Vector2[MAX_PLAYERS];
            try
            {
                int count = 0;
                foreach (Vector2 spawn in maze.Spawns)
                {
                    spawns[count++] = spawn;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            // Set discovered Maze
            char[][] discoveredMaze = new char[maze.Rows][];
            for (int i = 0; i < maze.Rows; i++)
            {
                discoveredMaze[i] = new char[maze.Cols];
                for (int j = 0; j < maze.Cols; j++)
                {
                    discoveredMaze[i][j] = '?';
                }
            }

            Socket listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint serverEP = new IPEndPoint(IPAddress.Any, 5000);
            listenerSocket.Bind(serverEP);
            listenerSocket.Listen(10);
            listenerSocket.Blocking = false;

            Console.WriteLine($"Server listening on {serverEP}");

            List<ClientConnection> clients = new List<ClientConnection>();
            byte[] buffer = new byte[1024];
            int playerId = 1;

#if DEBUG
            ServerDebug.StartClients(2);
#endif

            while (true)
            {
                List<Socket> readList = clients.Select(s => s.Socket).ToList();
                readList.Add(listenerSocket);
                Socket.Select(readList, null, null, 100_000);

                foreach (Socket socket in readList)
                {
                    if (socket == listenerSocket)
                    {
                        Socket clientSocket = listenerSocket.Accept();
                        if (clients.Count < MAX_PLAYERS)
                        {
                            Console.WriteLine($"Client connected: {clientSocket.RemoteEndPoint}");

                            Player player = new Player(playerId++, spawns[clients.Count]);
                            clients.Add(new ClientConnection(clientSocket, player));

                            if (clients.Count == MAX_PLAYERS)
                            {
                                Console.WriteLine($"{clients.Count}/{MAX_PLAYERS} players connected. Game started.");
                                BroadcastState(clients, discoveredMaze);
                            }
                        }
                        else
                        {
                            byte[] message = [(byte)MessageType.ServerFull];
                            Network.Send(clientSocket, message);
                            clientSocket.Shutdown(SocketShutdown.Send);
                            clientSocket.Close();
                        }
                    }
                    else
                    {
                        try
                        {
                            byte[] data = Network.Receive(socket);

                            switch ((MessageType)data[0])
                            {
                                case MessageType.Move:
                                    if (data.Length != 2) break;

                                    Player player = clients.First(c => c.Socket == socket).Player;

                                    Vector2 step = (Direction)data[1] switch
                                    {
                                        Direction.Up => new Vector2(0, -1),
                                        Direction.Down => new Vector2(0, 1),
                                        Direction.Left => new Vector2(-1, 0),
                                        Direction.Right => new Vector2(1, 0),
                                        _ => new Vector2(0, 0)
                                    };

                                    if (player.MoveTo(player.Position + step, maze))
                                    {
                                        BroadcastState(clients, discoveredMaze);
                                    }
                                    break;
                            }
                        }
                        catch (SocketException)
                        {
                            Disconnect(socket, clients);
                            BroadcastState(clients, discoveredMaze);
                        }
                    }
                }
            }
        }

        static void BroadcastState(List<ClientConnection> clients, char[][] discoveredMaze)
        {
            string[] exploredMap = discoveredMaze.Select(row => new string(row)).ToArray();
            GameState state = new GameState(clients.Select(c => c.Player.GetState()).ToList(), exploredMap);
            byte[] message = [(byte)MessageType.State, .. JsonSerializer.SerializeToUtf8Bytes(state)];

            foreach (ClientConnection client in clients)
            {
                Network.Send(client.Socket, message);
            }
        }

        static void Disconnect(Socket socket, List<ClientConnection> clients)
        {
            Console.WriteLine($"Client disconnected: {socket.RemoteEndPoint}");
            clients.RemoveAll(s => s.Socket == socket);
            socket.Close();
        }
    }
}
