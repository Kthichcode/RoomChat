using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.Write("Nhap IP Server: ");
        string ip = Console.ReadLine();

        TcpClient client = new TcpClient(ip, 8888);
        NetworkStream stream = client.GetStream();

        Thread t = new Thread(() => Receive(stream));
        t.Start();

        while (true)
        {
            string msg = Console.ReadLine();
            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);
        }
    }

    static void Receive(NetworkStream stream)
    {
        byte[] buffer = new byte[1024];

        while (true)
        {
            int bytes = stream.Read(buffer, 0, buffer.Length);
            string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
            Console.WriteLine(msg);
        }
    }
}
