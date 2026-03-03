using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Animal
{
    public class AnimalResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime BornAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsAlive { get; set; }
        public int ProductCount { get; set; }
        public int RemainingMinutes { get; set; }
    }
}
