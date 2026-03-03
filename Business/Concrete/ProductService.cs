using Business.Abstract;
using Business.DTOs.Common;
using Business.DTOs.Product;
using Business.Exceptions;
using Business.Helpers;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Business.Concrete;

public class ProductService : IProductService
{
    private readonly FarmDbContext _context;

    public ProductService(FarmDbContext context)
    {
        _context = context;
    }
     
    public async Task<PagedResult<ProductResponseDto>> GetProductsAsync(GetProductsDto dto)
    {
        var query = _context.Products
          .Include(p => p.Animal)
          .ThenInclude(a => a.Farm)
          .AsQueryable()
          .WhereIf(dto.Id.HasValue, p => p.Id == dto.Id.Value)
          .WhereIf(dto.Type.HasValue, p => p.Type == dto.Type.Value)
          .WhereIf(dto.MinPrice.HasValue, p => p.SalePrice >= dto.MinPrice.Value)
          .WhereIf(dto.MaxPrice.HasValue, p => p.SalePrice <= dto.MaxPrice.Value);


        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Type = p.Type.ToString(),
                SalePrice = p.SalePrice,
                IsSold = p.IsSold, 
                ProducedAt = p.ProducedAt,
                AnimalName = p.Animal.Name,
                AnimalType = p.Animal.Type.ToString()
            })
            .ToListAsync();

        return new PagedResult<ProductResponseDto>
        {
            Items = items,
            Page = dto.Page,
            PageSize = dto.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task SellProductAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            throw new ProductException(ErrorCodes.ProductNotFound);
        product.IsSold = true;
        product.SoldAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task ProduceProductsAsync()
    {
        var animals = await _context.Animals.ToListAsync();
        foreach (var animal in animals)
        {
            var product = new Product
            {
                AnimalId = animal.Id,
                Type = ProductType.Milk, // örnek, animal tipine göre ayarlanabilir
                SalePrice = animal.Price / 2,
                ProducedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
        }
        await _context.SaveChangesAsync();
    }
}
