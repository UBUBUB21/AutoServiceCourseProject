using System.ComponentModel.DataAnnotations;

namespace AutoService.Models;

public enum OrderStatus
{
    [Display(Name = "Новый")]
    New,
    [Display(Name = "В работе")]
    InProgress,
    [Display(Name = "Выполнен")]
    Completed,
    [Display(Name = "Отменён")]
    Cancelled
}

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    [DisplayFormat(DataFormatString = "{0:F0}", ApplyFormatInEditMode = true)] 
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }

    public int ClientId { get; set; }
    public Clients? Client { get; set; }

    // ДОБАВЬТЕ ЭТУ СТРОКУ (связь с услугами)
    public ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
}