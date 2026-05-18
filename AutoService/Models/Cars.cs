namespace AutoService.Models;

public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;      // Марка
    public string Model { get; set; } = string.Empty;      // Модель
    public int Year { get; set; }                          // Год выпуска
    public string LicensePlate { get; set; } = string.Empty; // Госномер
    public string? Vin { get; set; }                       // VIN номер
    public string? Color { get; set; }                     // Цвет
    public int EngineVolume { get; set; }                  // Объём двигателя (см³)
                                                           // Внешний ключ и связь с клиентом
    public int ClientId { get; set; }
    public Clients? Client { get; set; } = null!;
}