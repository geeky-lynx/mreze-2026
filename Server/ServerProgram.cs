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
            ExploredMap exploredMap = new ExploredMap(maze);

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
                            Player player = new Player(playerId++, spawns[clients.Count]);
                            clients.Add(new ClientConnection(clientSocket, player));

                            Console.WriteLine($"Client connected: {clientSocket.RemoteEndPoint}");

                            if (clients.Count == MAX_PLAYERS)
                            {
                                exploredMap.Discover(player);
                                BroadcastState(clients, exploredMap);

                                Console.WriteLine($"{clients.Count}/{MAX_PLAYERS} players connected. Game started.");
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
                                    Direction newDirection = (Direction)data[1];
                                    Direction oldDirection = player.FacingDirection;
                                    int step = 1;

                                    bool playerMoved = player.MoveTo(newDirection, step, maze);
                                    if (playerMoved || player.FacingDirection != oldDirection)
                                    {
                                        exploredMap.Discover(player);
                                        BroadcastState(clients, exploredMap);
                                    }
                                    break;
                            }
                        }
                        catch (SocketException)
                        {
                            Disconnect(socket, clients);
                            BroadcastState(clients, exploredMap);
                        }
                    }
                }
            }
        }

        static void BroadcastState(List<ClientConnection> clients, ExploredMap exploredMap)
        {
            GameState state = new GameState(clients.Select(c => c.Player.GetState()).ToList(), exploredMap.ToRows());
            byte[] message = [(byte)MessageType.State, .. JsonSerializer.SerializeToUtf8Bytes(state)];

            foreach (ClientConnection client in clients)
            {
                Network.Send(client.Socket, message);
            }
        }

        static void Disconnect(Socket socket, List<ClientConnection> clients)
        {
            EndPoint closedEndpoint = socket.RemoteEndPoint;

            clients.RemoveAll(s => s.Socket == socket);
            socket.Close();

            Console.WriteLine($"Client disconnected: {closedEndpoint}");
        }
    }
}
