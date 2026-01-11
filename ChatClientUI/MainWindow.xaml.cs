using System.Collections.ObjectModel;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Documents;

namespace ChatClientUI
{
    public class ChatMessage
    {
        public string Sender { get; set; }
        public string Content { get; set; }
        public bool IsMe { get; set; }
    }

    public class BooleanToVisibilityInverseConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool b && b) return Visibility.Collapsed;
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public partial class MainWindow : Window
    {
        TcpClient client;
        NetworkStream stream;
        public ObservableCollection<ChatMessage> Messages { get; set; }
        private string MyName;

        public MainWindow()
        {
            InitializeComponent();
            Messages = new ObservableCollection<ChatMessage>();
            lstChat.ItemsSource = Messages;
        }

        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            MyName = txtName.Text;
            try
            {
                client = new TcpClient("127.0.0.1", 8888);
                stream = client.GetStream();

                Thread t = new Thread(Receive);
                t.IsBackground = true;
                t.Start();

                LoginOverlay.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to server: " + ex.Message);
            }
        }

        void Receive()
        {
            byte[] buffer = new byte[1024];
            while (true)
            {
                try
                {
                    int bytes = stream.Read(buffer, 0, buffer.Length);
                    if (bytes == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytes);

                    Dispatcher.Invoke(() =>
                    {
                        ParseAndAddMessage(msg);
                    });
                }
                catch
                {
                    break;
                }
            }
        }

        private void ParseAndAddMessage(string msg)
        {
            // Format expectation: "Name: Message"
            string sender = "Unknown";
            string content = msg;
            bool isMe = false;

            int colonIndex = msg.IndexOf(':');
            if (colonIndex > 0)
            {
                sender = msg.Substring(0, colonIndex).Trim();
                content = msg.Substring(colonIndex + 1).Trim();
            }

            if (sender.Equals(MyName, StringComparison.OrdinalIgnoreCase))
            {
                isMe = true;
            }

            Messages.Add(new ChatMessage { Sender = sender, Content = content, IsMe = isMe });
            lstChat.ScrollIntoView(Messages.Last());
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true; // Prevent newline
                SendMessage();
            }
        }

        private void SendMessage()
        {
            if (client == null || !client.Connected) return;
            
            // Emoji.Wpf.RichTextBox exposes a Text property that handles the emoji serialization
            string msgContent = txtInput.Text;
            if (string.IsNullOrWhiteSpace(msgContent)) return;

            // Send format: "Name: Content"
            string fullMsg = $"{MyName}: {msgContent}";
            
            byte[] data = Encoding.UTF8.GetBytes(fullMsg);
            try
            {
                stream.Write(data, 0, data.Length);
                txtInput.Text = ""; // Clear text
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending: " + ex.Message);
            }
        }

        private void EmojiPicker_SelectionChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
             if (e.PropertyName == "Selection")
             {
                 if (sender is Emoji.Wpf.Picker picker && !string.IsNullOrEmpty(picker.Selection))
                 {
                     txtInput.AppendText(picker.Selection);
                     txtInput.CaretPosition = txtInput.Document.ContentEnd;
                     txtInput.Focus();
                     btnEmoji.IsChecked = false;
                     picker.Selection = ""; 
                 }
             }
        }
    }
}