using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static List<TcpClient> clients = new List<TcpClient>();

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 8888);
        server.Start();

        Console.WriteLine("Server dang chay...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            clients.Add(client);
            Console.WriteLine("Co nguoi vua ket noi!");

            Thread t = new Thread(() => HandleClient(client));
            t.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        while (true)
        {
            int bytes = stream.Read(buffer, 0, buffer.Length);
            if (bytes == 0) break;

            string message = Encoding.UTF8.GetString(buffer, 0, bytes);
            Console.WriteLine(message);

            Broadcast(message);
        }

        clients.Remove(client);
        client.Close();
    }

    static void Broadcast(string msg)
    {
        byte[] data = Encoding.UTF8.GetBytes(msg);

        foreach (var c in clients)
        {
            NetworkStream s = c.GetStream();
            s.Write(data, 0, data.Length);
        }
    }
}
