using Business.Abstract;
using Business.DTOs.Animal;
using Business.DTOs.Common;
using Business.Exceptions;
using Business.Helpers;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Business.Concrete;


public class AnimalService : IAnimalService
{
    private readonly FarmDbContext _db;
    private readonly ILogger<AnimalService> _logger;

    public AnimalService(FarmDbContext db, ILogger<AnimalService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PagedResult<AnimalResponseDto>> GetAnimalsAsync(int userId, GetAnimalsDto dto)
    {
        var farm = await _db.Farms.FirstOrDefaultAsync(f => f.UserId == userId);
        if (farm == null)
            return new PagedResult<AnimalResponseDto> { Page = dto.Page, PageSize = dto.PageSize };

        var query = _db.Animals
         .Include(a => a.Products)
         .Where(a => a.FarmId == farm.Id)
         .WhereIf(dto.Id.HasValue, a => a.Id == dto.Id.Value)
         .WhereIf(dto.Type.HasValue, a => a.Type == dto.Type.Value)
         .WhereIf(dto.IsAlive.HasValue, a => a.IsAlive == dto.IsAlive.Value)
         .WhereIf(dto.MinPrice.HasValue, a => a.Price >= dto.MinPrice.Value)
         .WhereIf(dto.MaxPrice.HasValue, a => a.Price <= dto.MaxPrice.Value)
         .WhereIf(!string.IsNullOrWhiteSpace(dto.Name), a => a.Name.Contains(dto.Name));


        var totalCount = await query.CountAsync();

        var animals = await query
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync();

        return new PagedResult<AnimalResponseDto>
        {
            Items = animals.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            Page = dto.Page,
            PageSize = dto.PageSize
        };
    }

    public async Task<AnimalResponseDto> BuyAnimalAsync(int userId, BuyAnimalDto dto)
    {
        var template = AnimalConfig.Get(dto.Type);
        if (template == null)
            throw new AnimalException(ErrorCodes.InvalidAnimalType);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            throw new UserException(ErrorCodes.UserNotFound);

        if (user.Balance < template.Price)
        {
            _logger.LogWarning("User {UserId} insufficient balance. Required: {Price}, Available: {Balance}", userId, template.Price, user.Balance);
            throw new AnimalException(ErrorCodes.InsufficientBalance);
        }

        var farm = await _db.Farms.FirstOrDefaultAsync(f => f.UserId == userId);
        if (farm == null)
            throw new AnimalException(ErrorCodes.FarmRequiredToBuyAnimal);

        user.Balance -= template.Price;

        var animal = new Animal
        {
            Name = dto.Name,
            Type = dto.Type,
            Price = template.Price,
            LifespanInMinutes = template.LifespanMinutes,
            ProductionIntervalInMinutes = template.ProductionIntervalMinutes,
            ExpiresAt = DateTime.UtcNow.AddMinutes(template.LifespanMinutes),
            FarmId = farm.Id
        };

        _db.Animals.Add(animal);
        await _db.SaveChangesAsync();
        _logger.LogInformation("User {UserId} bought {Type} '{Name}' for {Price}", userId, dto.Type, dto.Name, template.Price);

        return MapToDto(animal);
    }

    public async Task SellAnimalAsync(int userId, int animalId)
    {
        var farm = await _db.Farms.FirstOrDefaultAsync(f => f.UserId == userId);
        if (farm == null)
            throw new FarmException(ErrorCodes.FarmNotFound);

        var animal = await _db.Animals
            .FirstOrDefaultAsync(a => a.Id == animalId && a.FarmId == farm.Id && a.IsAlive);
        if (animal == null)
            throw new AnimalException(ErrorCodes.AnimalNotFound);

        var sellPrice = Math.Round(animal.Price * 0.5m, 2);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        user!.Balance += sellPrice;
        animal.IsAlive = false;

        await _db.SaveChangesAsync();
        _logger.LogInformation("User {UserId} sold animal '{Name}' for {Price}", userId, animal.Name, sellPrice);
    }

    private static AnimalResponseDto MapToDto(Animal a) => new()
    {
        Id = a.Id,
        Name = a.Name,
        Type = a.Type.ToString(),
        Price = a.Price,
        BornAt = a.BornAt,
        ExpiresAt = a.ExpiresAt,
        IsAlive = a.IsAlive,
        ProductCount = a.Products?.Count ?? 0,
        RemainingMinutes = Math.Max(0, (int)(a.ExpiresAt - DateTime.UtcNow).TotalMinutes)
    };

}
