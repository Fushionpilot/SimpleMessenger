
using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;


namespace Server
{
    internal class ClientHandler
    {
        TcpClient client;
        NetworkStream stream;

        public ClientHandler(TcpClient client)
        {
            this.client = client;
            stream = client.GetStream();
        }

        public void Handle()
        {
            try
            {
                byte[] buffer = new byte[1024];

                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                    {
                        break;
                    }

                    string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine("received: " + request);

                    string response;
                    try
                    {
                        response = ProcessRequest(request);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("error: " + ex.Message);
                        response = "error";
                    }

                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    stream.Write(responseBytes, 0, responseBytes.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
        }

        string ProcessRequest(string request)
        {
            string[] parts = request.Split('|');

            string command = parts[0];

            if (command == "LOGIN")
            {
                string user = parts[1];
                string pass = parts[2];

                bool success = DbTest.Login(user, pass);

                if (success == true)
                {
                    return "OK";
                }
                else
                {
                    return "FAIL";
                }
            }

            if (command == "REGISTER")
            {
                string user = parts[1];
                string pass = parts[2];

                bool success = DbTest.Register(user, pass);

                if (success == true)
                {
                    return "OK";
                }
                else
                {
                    return "FAIL";
                }
            }

            if (command == "SEND")
            {
                if (parts.Length < 4)
                {
                    return "error";
                }

                string from = parts[1];
                string to = parts[2];
                string message = parts[3];

                DbTest.SaveMessage(from, to, message);
                return "OK";
            }

            if (command == "GET")
            {
                string from = parts[1];
                string to = parts[2];

                return DbTest.GetMessages(from, to);
            }

            if (command == "USERS")
            {
                return DbTest.GetAllUsers();
            }

            return "unknown";
        }
    }
}

