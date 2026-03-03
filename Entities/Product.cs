using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities;

public class Product
{
    public int Id { get; set; }
    public ProductType Type { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsSold { get; set; } = false;
    public DateTime ProducedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SoldAt { get; set; }

    public int AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
}
