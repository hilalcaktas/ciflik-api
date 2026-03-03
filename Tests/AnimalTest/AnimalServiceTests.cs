using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Business.Concrete;
using Business.DTOs.Animal;
using Business.Exceptions;
using Entities;
using Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Tests.AnimalTest
{
    public class AnimalServiceTests
    {
        // Mocking: Logger sahte olarak ekleniyor
        private AnimalService CreateService(FarmDbContext context)
        {
            var loggerMock = new Mock<ILogger<AnimalService>>();
            return new AnimalService(context, loggerMock.Object);
        }

        // Arrange: InMemory veritabanı oluşturuluyor
        private FarmDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<FarmDbContext>()
                .UseInMemoryDatabase(System.Guid.NewGuid().ToString())
                .Options;
            return new FarmDbContext(options);
        }

        // Helper: Kullanıcı ve farm eklemek için
        private (FarmDbContext db, AnimalService service) SetupWithUserAndFarm(decimal balance = 1000)
        {
            var db = CreateInMemoryDb();
            var user = new User { Id = 1, Balance = balance };
            var farm = new Farm { Id = 1, UserId = 1 };
            db.Users.Add(user);
            db.Farms.Add(farm);
            db.SaveChanges();
            return (db, CreateService(db));
        }

        // Helper: Hayvan eklemek için
        private void AddAnimal(FarmDbContext db, int farmId, string name, AnimalType type, decimal price)
        {
            db.Animals.Add(new Animal { Id = 1, Name = name, Type = type, Price = price, FarmId = farmId, IsAlive = true });
            db.SaveChanges();
        }

        [Fact]
        public async Task BuyAnimalAsync_ShouldThrow_WhenInvalidAnimalType()
        {
            // Arrange
            var (db, service) = SetupWithUserAndFarm();
            var dto = new BuyAnimalDto { Type = (AnimalType)999, Name = "GhostAnimal" };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<AnimalException>(() => service.BuyAnimalAsync(1, dto));

            // Assert
            Assert.Equal(ErrorCodes.InvalidAnimalType, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.InvalidAnimalType), ex.Message);

        }

        [Fact]
        public async Task BuyAnimalAsync_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var service = CreateService(db);
            var dto = new BuyAnimalDto { Type = AnimalType.Cow, Name = "TestCow" };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<UserException>(() => service.BuyAnimalAsync(99, dto));

            // Assert
            Assert.Equal(ErrorCodes.UserNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.UserNotFound), ex.Message);

        }

        [Fact]
        public async Task BuyAnimalAsync_ShouldThrow_WhenInsufficientBalance()
        {
            // Arrange
            var (db, service) = SetupWithUserAndFarm(balance: 10);
            var dto = new BuyAnimalDto { Type = AnimalType.Cow, Name = "PoorCow" };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<AnimalException>(() => service.BuyAnimalAsync(1, dto));

            // Assert
            Assert.Equal(ErrorCodes.InsufficientBalance, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.InsufficientBalance), ex.Message);

        }

        [Fact]
        public async Task BuyAnimalAsync_ShouldThrow_WhenFarmNotFound()
        {
            // Arrange: Kullanıcı var ama farm yok
            var db = CreateInMemoryDb();
            var user = new User { Id = 1, Balance = 1000 };
            db.Users.Add(user);
            db.SaveChanges();
            var service = CreateService(db);
            var dto = new BuyAnimalDto { Type = AnimalType.Cow, Name = "FarmLessCow" };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<AnimalException>(() => service.BuyAnimalAsync(1, dto));

            // Assert
            Assert.Equal(ErrorCodes.FarmRequiredToBuyAnimal, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.FarmRequiredToBuyAnimal), ex.Message);

        }

        [Fact]
        public async Task BuyAnimalAsync_ShouldAddAnimalAndReduceBalance_WhenSuccessful()
        {
            // Arrange
            var (db, service) = SetupWithUserAndFarm(balance: 1000);
            var dto = new BuyAnimalDto { Type = AnimalType.Cow, Name = "HappyCow" };

            // Act
            var result = await service.BuyAnimalAsync(1, dto);

            // Assert
            var user = await db.Users.FindAsync(1);
            var animal = await db.Animals.FindAsync(1);
            Assert.Equal("HappyCow", result.Name);
            Assert.True(user!.Balance < 1000);
            Assert.NotNull(animal);
        }

        [Fact]
        public async Task SellAnimalAsync_ShouldThrow_WhenFarmNotFound()
        {
            // Arrange: Kullanıcı var ama farm yok
            var db = CreateInMemoryDb();
            var user = new User { Id = 1, Balance = 100 };
            db.Users.Add(user);
            db.SaveChanges();
            var service = CreateService(db);

            // Act + Assert
            var ex = await Assert.ThrowsAsync<FarmException>(() => service.SellAnimalAsync(1, 1));

            // Assert
            Assert.Equal(ErrorCodes.FarmNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.FarmNotFound), ex.Message);

        }

        [Fact]
        public async Task SellAnimalAsync_ShouldThrow_WhenAnimalNotFound()
        {
            // Arrange: Farm var ama hayvan yok
            var (db, service) = SetupWithUserAndFarm();

            // Act + Assert
            var ex = await Assert.ThrowsAsync<AnimalException>(() => service.SellAnimalAsync(1, 999));

            // Assert
            Assert.Equal(ErrorCodes.AnimalNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.AnimalNotFound), ex.Message);

        }

        [Fact]
        public async Task SellAnimalAsync_ShouldUpdateBalanceAndMarkAnimalDead_WhenSuccessful()
        {
            // Arrange
            var (db, service) = SetupWithUserAndFarm(balance: 100);
            AddAnimal(db, 1, "Cow", AnimalType.Cow, 200);

            // Act
            await service.SellAnimalAsync(1, 1);

            // Assert
            var user = await db.Users.FindAsync(1);
            var animal = await db.Animals.FindAsync(1);
            Assert.Equal(200, user!.Balance); // 100 + (200 * 0.5)
            Assert.False(animal!.IsAlive);
        }
    }
}