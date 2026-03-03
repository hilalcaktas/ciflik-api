using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Animal
{
        public class GetAnimalsDto
        {
            public int Page { get; set; } = 1;
            public int PageSize { get; set; } = 10;
            public int? Id { get; set; }
            public string Name { get; set; }
            public AnimalType? Type { get; set; }
            public bool? IsAlive { get; set; }
            public decimal? MinPrice { get; set; }
            public decimal? MaxPrice { get; set; }
        }
}


