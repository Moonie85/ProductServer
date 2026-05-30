using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ProductServer
{
    public class ProductTcpServer : IDisposable
    {
        private readonly Socket _serverSocket;
        private Socket? _clientSocket;
        private const int BufferSize = 8192;

        // Статический список для хранения всех полученных продуктов
        public static List<Product> Products { get; } = new List<Product>();

        public ProductTcpServer(EndPoint endPoint, int backlog)
        {
            _serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _serverSocket.Bind(endPoint);
            _serverSocket.Listen(backlog);
        }

        public async Task<Product?> ReceiveProductAsync()
        {
            _clientSocket = await _serverSocket.AcceptAsync();
            Console.WriteLine($"Клиент подключился: {_clientSocket.RemoteEndPoint}");

            int readBytes;
            var buffer = new byte[BufferSize];
            var requestBuilder = new StringBuilder();

            do
            {
                readBytes = await _clientSocket.ReceiveAsync(buffer);
                var request = Encoding.UTF8.GetString(buffer, 0, readBytes);
                requestBuilder.Append(request);
            }
            while (readBytes > 0);

            string json = requestBuilder.ToString();
            Console.WriteLine($"Получен JSON: {json}");

            try
            {
                var product = JsonSerializer.Deserialize<Product>(json);
                return product;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Ошибка десериализации: {ex.Message}");
                return null;
            }
        }

        public async Task SendResponseAsync(string response)
        {
            if (_clientSocket != null)
            {
                var responseBytes = Encoding.UTF8.GetBytes(response);
                await _clientSocket.SendAsync(responseBytes);
                _clientSocket.Dispose();
                _clientSocket = null;
            }
        }

        public void Dispose()
        {
            _serverSocket?.Dispose();
            _clientSocket?.Dispose();
        }
    }
}