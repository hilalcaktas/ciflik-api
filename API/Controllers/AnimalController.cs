using System.Security.Claims;
using Business.Abstract;
using Business.DTOs.Animal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnimalController : ControllerBase
{
    private readonly IAnimalService _animalService;
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public AnimalController(IAnimalService animalService) => _animalService = animalService;

    [HttpGet]
    public async Task<IActionResult> GetAnimals([FromQuery] GetAnimalsDto dto)
    {
        var animals = await _animalService.GetAnimalsAsync(UserId, dto);
        return Ok(animals);
    }

    [HttpPost("buy")]
    public async Task<IActionResult> BuyAnimal([FromBody] BuyAnimalDto dto)
    {
        var animal = await _animalService.BuyAnimalAsync(UserId, dto);
        return Ok(animal);
    }

    [HttpPost("sell/{animalId}")]
    public async Task<IActionResult> SellAnimal(int animalId)
    {
        await _animalService.SellAnimalAsync(UserId, animalId);
        return Ok();
    }
}