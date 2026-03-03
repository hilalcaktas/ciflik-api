using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Product
{
    public class GetProductsDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? Id { get; set; }
        public ProductType? Type { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
