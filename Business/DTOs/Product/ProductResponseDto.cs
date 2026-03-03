using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Product
{
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal SalePrice { get; set; }
        public bool IsSold { get; set; }
        public DateTime ProducedAt { get; set; }
        public string AnimalName { get; set; } = string.Empty;
        public string AnimalType { get; set; } = string.Empty;
    }
}
