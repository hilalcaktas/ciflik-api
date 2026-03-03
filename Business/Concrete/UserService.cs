using Business.Abstract;
using Business.DTOs.User;
using Business.Exceptions;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Business.Concrete;


public class UserService : IUserService
{
    private readonly FarmDbContext _db;
    private readonly ILogger<UserService> _logger;

    public UserService(FarmDbContext db, ILogger<UserService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<UserResponseDto> GetProfileAsync(int userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            throw new UserException(ErrorCodes.UserNotFound);

        return MapToDto(user);
    }

    public async Task<UserResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            throw new UserException(ErrorCodes.UserNotFound);

        if (dto.Username != null)
        {
            var taken = await _db.Users.AnyAsync(u => u.Username == dto.Username && u.Id != userId);
            if (taken)
            {
                _logger.LogWarning("Username {Username} already taken", dto.Username);
                throw new UserException(ErrorCodes.UsernameAlreadyTaken);
            }
            user.Username = dto.Username;
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("User {UserId} updated profile", userId);

        return MapToDto(user);
    }

    private static UserResponseDto MapToDto(Entities.User u) => new()
    {
        Id = u.Id,
        Username = u.Username,
        Balance = u.Balance,
        CreatedAt = u.CreatedAt
    };

}
