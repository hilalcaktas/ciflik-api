using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities;

public class Animal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public AnimalType Type { get; set; }
    public decimal Price { get; set; }
    public int LifespanInMinutes { get; set; }
    public int ProductionIntervalInMinutes { get; set; }
    public DateTime BornAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime LastProductionAt { get; set; } = DateTime.UtcNow;
    public bool IsAlive { get; set; } = true;

    public int FarmId { get; set; }
    public Farm Farm { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
