using Business.Concrete;
using Business.DTOs.User;
using Business.Exceptions;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Tests.UserTest
{
    public class UserServiceTests
    {
        // Helper: InMemory DbContext
        private FarmDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<FarmDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new FarmDbContext(options);
        }

        //Helper: Service + Logger Mock
        private (UserService service, Mock<ILogger<UserService>> loggerMock) CreateService(FarmDbContext context)
        {
            var loggerMock = new Mock<ILogger<UserService>>();
            var service = new UserService(context, loggerMock.Object);
            return (service, loggerMock);
        }

        [Fact]
        public async Task GetProfileAsync_ShouldReturnUser_WhenExists()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var user = new User { Id = 1, Username = "Hilal", Balance = 500, CreatedAt = DateTime.UtcNow };
            db.Users.Add(user);
            db.SaveChanges();
            var (service, _) = CreateService(db);

            // Act
            var result = await service.GetProfileAsync(1);

            // Assert
            Assert.Equal("Hilal", result.Username);
            Assert.Equal(500, result.Balance);
        }

        [Fact]
        public async Task GetProfileAsync_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var (service, _) = CreateService(db);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UserException>(() => service.GetProfileAsync(999));
            Assert.Equal(ErrorCodes.UserNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.UserNotFound), ex.Message);
        }

        [Fact]
        public async Task UpdateProfileAsync_ShouldUpdateUsername_AndLogInformation()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var user = new User { Id = 1, Username = "OldName", Balance = 1000, CreatedAt = DateTime.UtcNow };
            db.Users.Add(user);
            db.SaveChanges();
            var (service, loggerMock) = CreateService(db);
            var dto = new UpdateProfileDto { Username = "NewName" };

            // Act
            var result = await service.UpdateProfileAsync(1, dto);

            // Assert
            Assert.Equal("NewName", result.Username);

            // Loglama doğrulaması
            loggerMock.Verify(
                l => l.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("User 1 updated profile")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateProfileAsync_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var (service, _) = CreateService(db);
            var dto = new UpdateProfileDto { Username = "NewName" };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UserException>(() => service.UpdateProfileAsync(999, dto));
            Assert.Equal(ErrorCodes.UserNotFound, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.UserNotFound), ex.Message);
        }

        [Fact]
        public async Task UpdateProfileAsync_ShouldThrow_WhenUsernameAlreadyTaken_AndLogWarning()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var user1 = new User { Id = 1, Username = "Hilal", Balance = 1000, CreatedAt = DateTime.UtcNow };
            var user2 = new User { Id = 2, Username = "TakenName", Balance = 500, CreatedAt = DateTime.UtcNow };
            db.Users.AddRange(user1, user2);
            db.SaveChanges();
            var (service, loggerMock) = CreateService(db);
            var dto = new UpdateProfileDto { Username = "TakenName" };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UserException>(() => service.UpdateProfileAsync(1, dto));
            Assert.Equal(ErrorCodes.UsernameAlreadyTaken, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.UsernameAlreadyTaken), ex.Message);

            // Loglama doğrulaması
            loggerMock.Verify(
                l => l.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Username TakenName already taken")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task GetProfileAsync_ShouldMapUserToDtoCorrectly()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var user = new User
            {
                Id = 1,
                Username = "Hilal",
                Balance = 750,
                CreatedAt = new DateTime(2026, 3, 3)
            };
            db.Users.Add(user);
            db.SaveChanges();
            var (service, _) = CreateService(db);

            // Act
            var result = await service.GetProfileAsync(1);

            // Assert (MapToDto doğrulaması)
            Assert.Equal(1, result.Id);
            Assert.Equal("Hilal", result.Username);
            Assert.Equal(750, result.Balance);
            Assert.Equal(new DateTime(2026, 3, 3), result.CreatedAt);
        }
    }
}