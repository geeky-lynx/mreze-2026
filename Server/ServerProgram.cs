using Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class ServerProgram
    {
        static void Main(string[] args)
        {
            Maze maze = Maze.Load("maze.txt");
            if (maze == null) return;

            Socket listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint clientEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000);
            listenerSocket.Bind(clientEP);
            listenerSocket.Listen(10);
            listenerSocket.Blocking = false;

            Console.WriteLine($"Server listening on {clientEP}");

            List<Socket> clients = new List<Socket>();
            byte[] buffer = new byte[1024];

#if DEBUG
            ServerDebug.StartClients(2);
#endif

            while (true)
            {
                List<Socket> readList = new List<Socket>(clients) { listenerSocket };
                Socket.Select(readList, null, null, 100_000);

                foreach (Socket socket in readList)
                {
                    if (socket == listenerSocket)
                    {
                        Socket clientSocket = listenerSocket.Accept();
                        Console.WriteLine($"Client connected: {clientSocket.RemoteEndPoint}");

                        clients.Add(clientSocket);
                        Network.Send(clientSocket, maze.ToBytes());
                    }
                    else
                    {
                        int bytesCount = socket.Receive(buffer, 0, buffer.Length, SocketFlags.None, out SocketError error);

                        if (error == SocketError.WouldBlock) continue;

                        if (error != SocketError.Success || bytesCount == 0)
                        {
                            Disconnect(socket, clients);
                            continue;
                        }
                    }
                }
            }
        }

        static void Disconnect(Socket socket, List<Socket> clients)
        {
            Console.WriteLine($"Client disconnected: {socket.RemoteEndPoint}");
            clients.Remove(socket);
            socket.Close();
        }
    }
}
