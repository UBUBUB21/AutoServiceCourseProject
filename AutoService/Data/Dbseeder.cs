using AutoService.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutoServiceContext>();

        await context.Database.MigrateAsync();

        if (await context.Clients.AnyAsync())
            return;

        // Клиенты
        var clients = new List<Clients>
        {
            new Clients { FullName = "Иван Петров", Phone = "+7-999-123-45-67", Email = "ivan@example.com", Address = "Москва, ул. Ленина 1", RegisteredAt = DateTime.UtcNow },
            new Clients { FullName = "Мария Сидорова", Phone = "+7-999-234-56-78", Email = "maria@example.com", Address = "Москва, ул. Пушкина 2", RegisteredAt = DateTime.UtcNow },
            new Clients { FullName = "Алексей Иванов", Phone = "+7-999-345-67-89", Email = "alex@example.com", Address = "Москва, ул. Гагарина 3", RegisteredAt = DateTime.UtcNow }
        };
        await context.Clients.AddRangeAsync(clients);
        await context.SaveChangesAsync();

        // Услуги
        var services = new List<Service>
        {
            new Service { Name = "Замена масла", Description = "Замена моторного масла", Price = 1500, DurationMinutes = 30 },
            new Service { Name = "Диагностика", Description = "Компьютерная диагностика", Price = 1000, DurationMinutes = 45 },
            new Service { Name = "Ремонт подвески", Description = "Ремонт ходовой части", Price = 3000, DurationMinutes = 120 },
            new Service { Name = "Шиномонтаж", Description = "Сезонная смена шин", Price = 2000, DurationMinutes = 60 }
        };
        await context.Services.AddRangeAsync(services);
        await context.SaveChangesAsync();

        // Запчасти
        var spareParts = new List<SpareParts>
        {
            new SpareParts { Name = "Масло моторное 5W-30", Article = "OIL-001", Price = 2500, Stock = 20 },
            new SpareParts { Name = "Фильтр масляный", Article = "FIL-002", Price = 500, Stock = 15 },
            new SpareParts { Name = "Тормозные колодки", Article = "BRK-003", Price = 1800, Stock = 10 }
        };
        await context.SpareParts.AddRangeAsync(spareParts);
        await context.SaveChangesAsync();
    }
}