using Business.Concrete;
using Business.DTOs.Product;
using Business.Exceptions;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests.ProductTest
{
    public class ProductServiceTests
    {
        //Helper
        private FarmDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<FarmDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FarmDbContext(options);
        }

        private ProductService CreateService(FarmDbContext context)
            => new ProductService(context);

        private Animal AddAnimal(FarmDbContext context, string name, AnimalType type, decimal price)
        {
            var animal = new Animal { Name = name, Type = type, Price = price };
            context.Animals.Add(animal);
            context.SaveChanges();
            return animal;
        }

        private Product AddProduct(FarmDbContext context, int animalId, ProductType type, decimal price)
        {
            var product = new Product { AnimalId = animalId, Type = type, SalePrice = price, ProducedAt = DateTime.UtcNow };
            context.Products.Add(product);
            context.SaveChanges();
            return product;
            
        }

        [Fact]
        public async Task GetProductsAsync_ShouldReturnFilteredProducts()
        {
            // Arrange
            var context = CreateContext();
            var animal = AddAnimal(context, "Cow", AnimalType.Cow, 1000);
            AddProduct(context, animal.Id, ProductType.Milk, 500);
            var service = CreateService(context);
            var dto = new GetProductsDto { MinPrice = 400, Page = 1, PageSize = 10 };

            // Act
            var result = await service.GetProductsAsync(dto);

            // Assert
            Assert.Single(result.Items);
            Assert.Equal("Cow", result.Items[0].AnimalName);
        }
        [Fact]
        public async Task SellProductAsync_ShouldThrowProductException_WhenProductNotFound()
        {
            // Arrange
            var context = CreateContext();
            var service = CreateService(context);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ProductException>(() => service.SellProductAsync(999));
            Assert.Equal(ErrorCodes.ProductNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.ProductNotFound), ex.Message);
        }

        [Fact]
        public async Task SellProductAsync_ShouldMarkProductAsSold()
        {
            // Arrange
            var context = CreateContext();
            var animal = AddAnimal(context, "Cow", AnimalType.Cow, 1000);
            var product = AddProduct(context, animal.Id, ProductType.Milk, 500);
            var service = CreateService(context);

            // Act
            await service.SellProductAsync(product.Id);

            // Assert
            var updated = await context.Products.FindAsync(product.Id);
            Assert.True(updated.IsSold);
            Assert.NotNull(updated.SoldAt);
        }

        [Fact]
        public async Task ProduceProductsAsync_ShouldCreateProductsForAnimals()
        {
            // Arrange
            var context = CreateContext();
            AddAnimal(context, "Cow", AnimalType.Cow, 1000);
            var service = CreateService(context);

            // Act
            await service.ProduceProductsAsync();

            // Assert
            var product = await context.Products.FirstAsync();
            Assert.Equal(500, product.SalePrice); // Price / 2
            Assert.Equal(ProductType.Milk, product.Type);
        }
    }
}