using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public static class Network
    {
        public static void Send(Socket socket, byte[] body)
        {
            // Setting first 4 bytes as the length of the message.
            byte[] message = new byte[4 + body.Length];
            BitConverter.GetBytes(body.Length).CopyTo(message, 0);
            body.CopyTo(message, 4);
            socket.Send(message);
        }

        public static byte[] Receive(Socket socket)
        {
            // First 4 bytes are the length of the message.
            int byteCount = BitConverter.ToInt32(ReadExact(socket, 4), 0);
            return ReadExact(socket, byteCount);
        }

        /**
         * Reads exact byte count from the socket, blocking until all bytes are received.
         */
        private static byte[] ReadExact(Socket socket, int count)
        {
            var data = new byte[count];
            int read = 0;

            while (read < count)
            {
                int n = socket.Receive(data, read, count - read, SocketFlags.None);
                if (n == 0) throw new SocketException((int)SocketError.ConnectionReset);
                read += n;
            }

            return data;
        }
    }
}
