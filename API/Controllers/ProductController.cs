using Business.Abstract;
using Business.DTOs.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService) => _productService = productService;

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] GetProductsDto dto)
    {
        var products = await _productService.GetProductsAsync(dto);
        return Ok(products);
    }

    [HttpPost("sell/{productId}")]
    public async Task<IActionResult> SellProduct(int productId)
    {
        await _productService.SellProductAsync(productId);
        return Ok();
    }
}