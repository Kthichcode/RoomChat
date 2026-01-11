using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Sockets;
using System.Text;
using System.Threading;


namespace ChatClientUI
{
    public partial class MainWindow : Window
    {
        TcpClient client;
        NetworkStream stream;

        public MainWindow()
        {
            InitializeComponent();

            client = new TcpClient("127.0.0.1", 8888);
            stream = client.GetStream();

            Thread t = new Thread(Receive);
            t.IsBackground = true;
            t.Start();
        }

        void Receive()
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                int bytes = stream.Read(buffer, 0, buffer.Length);
                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);

                Dispatcher.Invoke(() =>
                {
                    txtChat.AppendText(msg + "\n");
                });
            }
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            string msg = txtInput.Text;
            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);
            txtInput.Clear();
        }

    }
}