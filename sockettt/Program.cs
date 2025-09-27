using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    private static void SendHttpRequest(string url, int port = 80)
    {
        Uri uri = new Uri(url);

        byte[] requestBytes = Encoding.ASCII.GetBytes(@$"GET {uri.AbsolutePath} HTTP/1.1
Host: {uri.Host}
Connection: Close

");

        using Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
        socket.Connect(uri.Host, port);

        int bytesSent = 0;
        while (bytesSent < requestBytes.Length)
        {
            bytesSent += socket.Send(requestBytes, bytesSent, requestBytes.Length - bytesSent, SocketFlags.None);
        }

        byte[] responseBytes = new byte[1024];
        char[] responseChars = new char[1024];

        Console.WriteLine("\n--- HTML сторінка ---\n");

        while (true)
        {
            int bytesReceived = socket.Receive(responseBytes);

            if (bytesReceived == 0) break;

            int charCount = Encoding.ASCII.GetChars(responseBytes, 0, bytesReceived, responseChars, 0);
            Console.Out.Write(responseChars, 0, charCount);
        }
    }

    static void Main()
    {
        Console.Write("Введіть адресу сайту (наприклад, http://example.com): ");
        string url = Console.ReadLine();

        try
        {
            SendHttpRequest(url);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}
