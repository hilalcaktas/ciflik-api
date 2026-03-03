using Business.DTOs.Common;
using Business.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IProductService
    {
        Task<PagedResult<ProductResponseDto>> GetProductsAsync(GetProductsDto dto);
        Task SellProductAsync(int productId);
        Task ProduceProductsAsync();
    }
}
