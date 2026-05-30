using System.Net;
using ProductServer;

var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 8888);
var server = new ProductTcpServer(ipEndPoint, 1000);

Console.WriteLine("=== СЕРВЕР ЗАПУЩЕН ===");
Console.WriteLine($"Прослушивается адрес: {ipEndPoint}");
Console.WriteLine("Ожидание подключений...");
Console.WriteLine("Нажмите Ctrl+C для остановки\n");

while (true)
{
    // Получаем продукт от клиента
    var product = await server.ReceiveProductAsync();

    if (product != null)
    {
        // Добавляем в статический список
        ProductTcpServer.Products.Add(product);

        Console.WriteLine($"\n Продукт добавлен в список:");
        Console.WriteLine($"   {product}");
        Console.WriteLine($" Всего продуктов в базе: {ProductTcpServer.Products.Count}");

        // Выводим все продукты
        Console.WriteLine("\n--- Список всех продуктов ---");
        foreach (var p in ProductTcpServer.Products)
        {
            Console.WriteLine($"   {p}");
        }
        Console.WriteLine("-----------------------------\n");

        // Отправляем подтверждение клиенту
        await server.SendResponseAsync($"OK: Продукт добавлен. Всего продуктов: {ProductTcpServer.Products.Count}");
    }
    else
    {
        Console.WriteLine(" Ошибка: получен некорректный продукт");
        await server.SendResponseAsync("ERROR: Некорректный формат продукта");
    }
}