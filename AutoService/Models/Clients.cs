using System;
using System.Collections.Generic;

namespace AutoService.Models;

public partial class Clients
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    // Связи
    public ICollection<Car> Cars { get; set; } = new List<Car>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

