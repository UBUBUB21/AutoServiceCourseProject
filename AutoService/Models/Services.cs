namespace AutoService.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }

    // ДОБАВЬТЕ ЭТУ СТРОКУ (связь с заказами)
    public ICollection<OrderService>? OrderServices { get; set; } = new List<OrderService>();
}