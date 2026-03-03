using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Animal
{
    public class BuyAnimalDto
    {
        public string Name { get; set; } = string.Empty;
        public AnimalType Type { get; set; }
    }
}
