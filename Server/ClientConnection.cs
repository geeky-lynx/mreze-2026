using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    class ClientConnection
    {
        public Socket Socket { get; }
        public Player Player { get; }

        public ClientConnection(Socket socket, Player player)
        {
            Socket = socket;
            Player = player;
        }
    }
}
