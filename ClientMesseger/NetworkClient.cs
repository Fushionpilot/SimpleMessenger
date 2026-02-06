using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;


public class NetworkClient
{
    TcpClient client;
    NetworkStream stream;

    public bool Connect()
    {
        if (client == null || !client.Connected)
        {
            client = new TcpClient("127.0.0.1", 5000);
            stream = client.GetStream();
        }
        return true;
    }

    public string Send(string message)
    {
        try
        {
            if (stream == null || !client.Connected)
            {
                Connect();
            }

            byte[] data = Encoding.UTF8.GetBytes(message);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int bytes = stream.Read(buffer, 0, buffer.Length);

            if (bytes == 0)
            {
                return "error: no response";
            }
            return Encoding.UTF8.GetString(buffer, 0, bytes);
        }
        catch (Exception ex)
        {
            return "error: " + ex.Message;
        }
    }
}

