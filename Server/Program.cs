using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class Program
    {
        static Socket? _server;

        static List<Socket> _clients = new();

        static Random _random = new Random();

        static int _secretNumber = _random.Next(1, 101);

        static bool _gameOver = false;

        static async Task Main(string[] args)
        {
            Console.WriteLine($"Secret number: {_secretNumber}");

            _server = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);

            _server.Bind(new IPEndPoint(IPAddress.Any, 5000));

            _server.Listen(10);

            Console.WriteLine("Server started...");

            while (!_gameOver)
            {
                try
                {
                    Socket client = await _server.AcceptAsync();
                    _clients.Add(client);

                    _ = HandleClientAsync(client);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    break;
                }
            }
        }

        static async Task HandleClientAsync(Socket client)
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (!_gameOver)
                {
                    int bytes = await client.ReceiveAsync(buffer);

                    if (bytes == 0)
                        break;

                    string text = Encoding.UTF8.GetString(buffer, 0, bytes);

                    Console.WriteLine($"{client.RemoteEndPoint}: {text}");

                    if (!Int32.TryParse(text, out int guess))
                        continue;

                    string response;

                    if (guess > _secretNumber)
                    {
                        response = "Number is smaller";
                    }
                    else if (guess < _secretNumber)
                    {
                        response = "Number is bigger";
                    }
                    else
                    {
                        response = "You won!";

                        _gameOver = true;

                        string winner =
                            $"Player {client.RemoteEndPoint} won!";

                        byte[] winnerData =
                            Encoding.UTF8.GetBytes(winner);

                        foreach (var c in _clients.ToList())
                        {
                            try
                            {
                                await c.SendAsync(winnerData);
                            }
                            catch { }
                        }

                        Console.WriteLine(winner);

                        await Task.Delay(3000);

                        foreach (var c in _clients)
                        {
                            try
                            {
                                c.Shutdown(SocketShutdown.Both);
                                c.Close();
                            }
                            catch (Exception ex) 
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        _server?.Close();

                        return;
                    }

                    byte[] data =
                        Encoding.UTF8.GetBytes(response);

                    await client.SendAsync(data);
                }
            }
            catch
            {
                Console.WriteLine($"Disconnected: {client.RemoteEndPoint}");
            }
            finally
            {
                client.Close();
                _clients.Remove(client);
            }
        }
    }
}