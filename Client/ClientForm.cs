using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public partial class ClientForm : Form
    {
        private Socket _socket;

        public ClientForm()
        {
            InitializeComponent();

            _socket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);
        }

        private async void Client_Load(object sender, EventArgs e)
        {
            await _socket.ConnectAsync(
                IPAddress.Loopback,
                5000);
            // Instead of await(waiting for a variable)
            // Dummy variable which is used to prevent deadlock
            _ = ReceiveMessagesAsync();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            byte[] data =
                Encoding.UTF8.GetBytes(txtNumber.Text);

            await _socket.SendAsync(data);

            txtNumber.Clear();
        }

        private void SafeCloseSocket()
        {
            try
            {
                _socket.Shutdown(SocketShutdown.Both);
            }
            catch { }

            try
            {
                _socket.Close();
            }
            catch { }
        }

        private async Task ReceiveMessagesAsync()
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytes = await _socket.ReceiveAsync(buffer);

                    if (bytes == 0)
                    {
                        break;
                    }

                    string message =
                        Encoding.UTF8.GetString(buffer, 0, bytes);

                    Invoke(() =>
                    {
                        txtAnswer.Text = message;
                    });
                }
            }
            catch
            {
            }
            finally
            {
                SafeCloseSocket();

                Invoke(() =>
                {
                    MessageBox.Show("Server closed connection");
                    this.Close();
                });
            }
        }

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SafeCloseSocket();
        }
    }
}