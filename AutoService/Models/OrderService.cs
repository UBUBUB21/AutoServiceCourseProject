namespace AutoService.Models;

// Связь многие-ко-многим: Заказ <-> Услуга
public class OrderService
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Внешние ключи
    public int OrderId { get; set; }
    public Order? Order { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service? Service { get; set; } = null!;
}