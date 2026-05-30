using ProductClient;
using ProductServer;
using System.Net.Sockets;

Console.WriteLine("=== КЛИЕНТ ДЛЯ ОТПРАВКИ ПРОДУКТОВ ===");
Console.WriteLine("Для выхода введите 'exit'\n");

while (true)
{
    try
    {
        Console.WriteLine("--- Введите данные продукта ---");

        Console.Write("ID (целое число): ");
        var idInput = Console.ReadLine();
        if (idInput?.ToLower() == "exit") break;

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Ошибка: ID должен быть целым числом!\n");
            continue;
        }

        Console.Write("Название товара: ");
        var name = Console.ReadLine();
        if (name?.ToLower() == "exit") break;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Ошибка: Название не может быть пустым!\n");
            continue;
        }

        Console.Write("Цена (число, разделитель - запятая): ");
        var priceInput = Console.ReadLine();
        if (priceInput?.ToLower() == "exit") break;

        if (!decimal.TryParse(priceInput, out decimal price))
        {
            Console.WriteLine("Ошибка: Цена должна быть числом!\n");
            continue;
        }

        var product = new Product
        {
            Id = id,
            Name = name,
            Price = price
        };

        using var client = new ProductTcpClient("127.0.0.1", 8888);
        await client.OpenConnectionAsync();
        await client.SendProductAsync(product);

        var response = await client.ReceiveResponseAsync();
        Console.WriteLine($"Ответ сервера: {response}\n");
    }
    catch (SocketException ex)
    {
        Console.WriteLine($"Ошибка подключения: {ex.Message}");
        Console.WriteLine("Убедитесь, что сервер запущен!\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}\n");
    }
}

Console.WriteLine("Клиент завершил работу");