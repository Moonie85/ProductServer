using ProductServer;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ProductClient
{
    public class ProductTcpClient : IDisposable
    {
        private readonly Socket _socket;
        private readonly string _address;
        private readonly int _port;
        private const int BufferSize = 8192;

        public ProductTcpClient(string address, int port)
        {
            _port = port;
            _address = address;
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        public async Task OpenConnectionAsync()
        {
            await _socket.ConnectAsync(_address, _port);
            Console.WriteLine($"Подключение к серверу {_address}:{_port} установлено");
        }

        public async Task SendProductAsync(Product product)
        {
            string json = JsonSerializer.Serialize(product);
            Console.WriteLine($"Отправка JSON: {json}");

            var requestBytes = Encoding.UTF8.GetBytes(json);
            await _socket.SendAsync(requestBytes);
            _socket.Shutdown(SocketShutdown.Send);
        }

        public async Task<string> ReceiveResponseAsync()
        {
            int readBytes;
            var buffer = new byte[BufferSize];
            var responseBuilder = new StringBuilder();

            do
            {
                readBytes = await _socket.ReceiveAsync(buffer);
                var response = Encoding.UTF8.GetString(buffer, 0, readBytes);
                responseBuilder.Append(response);
            }
            while (readBytes > 0);

            return responseBuilder.ToString();
        }

        public void Dispose()
        {
            _socket.Dispose();
        }
    }
}