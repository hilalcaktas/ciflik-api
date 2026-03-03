using Business.Abstract;
using Business.DTOs.Farm;
using Business.Exceptions;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;



namespace Business.Concrete;
public class FarmService : IFarmService
{
    private readonly FarmDbContext _db;
    private readonly ILogger<FarmService> _logger;

    public FarmService(FarmDbContext db, ILogger<FarmService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<FarmResponseDto> GetFarmAsync(int userId)
    {
        var farm = await _db.Farms
            .Include(f => f.Animals.Where(a => a.IsAlive))
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (farm == null)
            throw new FarmException(ErrorCodes.FarmNotFound);

        return MapToDto(farm);
    }

    public async Task<FarmResponseDto> CreateFarmAsync(int userId, CreateFarmDto dto)
    {
        var exists = await _db.Farms.AnyAsync(f => f.UserId == userId);
        if (exists)
        {
            _logger.LogWarning("User {UserId} already has a farm", userId);
            throw new FarmException(ErrorCodes.FarmAlreadyExists);
        }

        var farm = new Farm
        {
            Name = dto.Name,
            Description = dto.Description,
            UserId = userId
        };

        _db.Farms.Add(farm);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Farm '{Name}' created for user {UserId}", dto.Name, userId);

        return MapToDto(farm);
    }

    public async Task<FarmResponseDto> UpdateFarmAsync(int userId, UpdateFarmDto dto)
    {
        var farm = await _db.Farms
            .Include(f => f.Animals)
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (farm == null)
            throw new FarmException(ErrorCodes.FarmNotFound);

        if (dto.Name != null) farm.Name = dto.Name;
        if (dto.Description != null) farm.Description = dto.Description;

        await _db.SaveChangesAsync();
        _logger.LogInformation("Farm updated for user {UserId}", userId);

        return MapToDto(farm);
    }

    private static FarmResponseDto MapToDto(Farm farm) => new()
    {
        Id = farm.Id,
        Name = farm.Name,
        Description = farm.Description,
        CreatedAt = farm.CreatedAt,
        AnimalCount = farm.Animals?.Count(a => a.IsAlive) ?? 0
    };

}

