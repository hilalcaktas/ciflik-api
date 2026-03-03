using Business.Concrete;
using Business.DTOs.Farm;
using Business.Exceptions;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Tests.FarmTest
{
    public class FarmServiceTest
    {
        private FarmService CreateService(FarmDbContext context)
        {
            var loggerMock = new Mock<ILogger<FarmService>>();
            return new FarmService(context, loggerMock.Object);
        }

        // Arrange: InMemory DbContext
        private FarmDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<FarmDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FarmDbContext(options);
        }

        // Helper: Kullanıcı eklemek için
        private User AddUser(FarmDbContext db, int id = 1)
        {
            var user = new User { Id = id, Balance = 1000 };
            db.Users.Add(user);
            db.SaveChanges();
            return user;
        }

        // Helper: Farm eklemek için
        private Farm AddFarm(FarmDbContext db, int userId, string name = "MyFarm")
        {
            var farm = new Farm { Id = 1, UserId = userId, Name = name };
            db.Farms.Add(farm);
            db.SaveChanges();
            return farm;
        }

        [Fact]
        public async Task GetFarmAsync_ShouldThrow_WhenFarmNotFound()
        {
            // Arrange
            var db = CreateInMemoryDb();
            AddUser(db);
            var service = CreateService(db);

            // Act + Assert
            var ex = await Assert.ThrowsAsync<FarmException>(() => service.GetFarmAsync(1));

            // Assert
            Assert.Equal(ErrorCodes.FarmNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.FarmNotFound), ex.Message);
        }

        [Fact]
        public async Task GetFarmAsync_ShouldReturnFarm_WhenExists()
        {
            // Arrange
            var db = CreateInMemoryDb();
            AddUser(db);
            AddFarm(db, 1);
            var service = CreateService(db);

            // Act
            var result = await service.GetFarmAsync(1);

            // Assert
            Assert.Equal("MyFarm", result.Name);
            Assert.Equal(0, result.AnimalCount);
        }

        [Fact]
        public async Task CreateFarmAsync_ShouldThrow_WhenFarmAlreadyExists()
        {
            // Arrange
            var db = CreateInMemoryDb();
            AddUser(db);
            AddFarm(db, 1);
            var service = CreateService(db);
            var dto = new CreateFarmDto { Name = "NewFarm", Description = "Desc" };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<FarmException>(() => service.CreateFarmAsync(1, dto));

            // Assert
            Assert.Equal(ErrorCodes.FarmAlreadyExists, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.FarmAlreadyExists), ex.Message);
        }

        [Fact]
        public async Task CreateFarmAsync_ShouldCreateFarm_WhenNotExists()
        {
            // Arrange
            var db = CreateInMemoryDb();
            AddUser(db);
            var service = CreateService(db);
            var dto = new CreateFarmDto { Name = "FreshFarm", Description = "Desc" };

            // Act
            var result = await service.CreateFarmAsync(1, dto);

            // Assert
            Assert.Equal("FreshFarm", result.Name);
            Assert.Equal("Desc", result.Description);
        }

        [Fact]
        public async Task UpdateFarmAsync_ShouldThrow_WhenFarmNotFound()
        {
            // Arrange
            var db = CreateInMemoryDb();
            AddUser(db);
            var service = CreateService(db);
            var dto = new UpdateFarmDto { Name = "UpdatedFarm" };

            // Act + Assert
            var ex = await Assert.ThrowsAsync<FarmException>(() => service.UpdateFarmAsync(1, dto));

            // Assert
            Assert.Equal(ErrorCodes.FarmNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.FarmNotFound), ex.Message);
        }

        [Fact]
        public async Task UpdateFarmAsync_ShouldUpdateFarm_WhenExists()
        {
            // Arrange
            var db = CreateInMemoryDb();
            AddUser(db);
            AddFarm(db, 1, "OldFarm");
            var service = CreateService(db);
            var dto = new UpdateFarmDto { Name = "UpdatedFarm", Description = "UpdatedDesc" };

            // Act
            var result = await service.UpdateFarmAsync(1, dto);

            // Assert
            Assert.Equal("UpdatedFarm", result.Name);
            Assert.Equal("UpdatedDesc", result.Description);
        }
    }
}