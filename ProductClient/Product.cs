namespace ProductServer
{
    public class Product
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required decimal Price { get; init; }

        public override string ToString()
        {
            return $"Id: {Id}, Название: {Name}, Цена: {Price:F2} руб.";
        }
    }
}