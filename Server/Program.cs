using Server;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class Program
    {
        static TcpListener listener;

        static void Main()
        {
            listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();

            Console.WriteLine("Server started on port 5000");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("Client connected");

                ClientHandler handler = new ClientHandler(client);
                new Thread(handler.Handle).Start();
            }
        }
    }
}

