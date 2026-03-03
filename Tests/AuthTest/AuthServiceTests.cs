using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Business.Concrete;
using Business.DTOs.Auth;
using Business.Exceptions;
using Entities;
using Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Tests.AuthTest
{
    public class AuthServiceTests
    {
        //  Helper: AuthService oluşturma Mocking ile
        private AuthService CreateService(FarmDbContext context)
        {
            var loggerMock = new Mock<ILogger<AuthService>>();

            // IConfiguration sahte olarak ekleniyor (JWT ayarları için)
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Jwt:Key", "supersecretkey1234567890supersecretkey"},
                {"Jwt:Issuer", "TestIssuer"},
                {"Jwt:Audience", "TestAudience"},
                {"Jwt:ExpireMinutes", "30"}
            };
            IConfiguration config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            return new AuthService(context, config, loggerMock.Object);
        }

        // Helper: InMemory veritabanı oluşturma
        private FarmDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<FarmDbContext>()
                .UseInMemoryDatabase(System.Guid.NewGuid().ToString())
                .Options;
            return new FarmDbContext(options);
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrow_WhenUsernameAlreadyExists()
        {
            // Arrange
            var db = CreateInMemoryDb();
            db.Users.Add(new User { Username = "Hilal", PasswordHash = "hash" });
            db.SaveChanges();
            var service = CreateService(db);
            var dto = new RegisterDto { Username = "Hilal", Password = "1234" };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<AuthException>(() => service.RegisterAsync(dto));

            // Assert
            Assert.Equal(ErrorCodes.UsernameAlreadyExists, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.UsernameAlreadyExists), ex.Message);
        }

        [Fact]
        public async Task RegisterAsync_ShouldCreateUser_WhenUsernameIsNew()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var service = CreateService(db);
            var dto = new RegisterDto { Username = "NewUser", Password = "1234" };

            // Act
            var result = await service.RegisterAsync(dto);

            // Assert
            Assert.Equal("NewUser", result.Username);
            Assert.Equal(1000m, result.Balance); // Başlangıç bakiyesi
            Assert.False(string.IsNullOrEmpty(result.Token)); // Token üretilmiş olmalı
        }


        [Fact]
        public async Task LoginAsync_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var service = CreateService(db);
            var dto = new LoginDto { Username = "Ghost", Password = "1234" };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<AuthException>(() => service.LoginAsync(dto));

            // Assert
            Assert.Equal(ErrorCodes.InvalidCredentials, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.InvalidCredentials), ex.Message);
        }

        [Fact]
        public async Task LoginAsync_ShouldThrow_WhenPasswordIsWrong()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var user = new User { Username = "Hilal", PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct") };
            db.Users.Add(user);
            db.SaveChanges();
            var service = CreateService(db);
            var dto = new LoginDto { Username = "Hilal", Password = "wrong" };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<AuthException>(() => service.LoginAsync(dto));

            // Assert
            Assert.Equal(ErrorCodes.InvalidCredentials, ex.Code);
            Assert.Equal(ErrorMessages.Get(ErrorCodes.InvalidCredentials), ex.Message);
        }
        [Fact]
        public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreCorrect()
        {
            // Arrange
            var db = CreateInMemoryDb();
            var user = new User
            {
                Id = 1,
                Username = "Hilal",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234")
            };
            db.Users.Add(user);
            db.SaveChanges();

            var service = CreateService(db);
            var dto = new LoginDto { Username = "Hilal", Password = "1234" };

            // Act
            var result = await service.LoginAsync(dto);

            // Assert
            Assert.Equal("Hilal", result.Username);
            Assert.False(string.IsNullOrEmpty(result.Token)); // Token üretilmiş olmalı
        }

    }
}