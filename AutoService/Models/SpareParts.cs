namespace AutoService.Models;

public class SpareParts
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;       // Название запчасти
    public string? Article { get; set; }                   // Артикул
    public decimal Price { get; set; }                     // Цена
    public int Stock { get; set; }                         // Количество на складе
}