using System.Security.Claims;
using Business.Abstract;
using Business.DTOs.Farm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FarmController : ControllerBase
{
    private readonly IFarmService _farmService;
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public FarmController(IFarmService farmService) => _farmService = farmService;

    [HttpGet]
    public async Task<IActionResult> GetFarm()
    {
        var farm = await _farmService.GetFarmAsync(UserId);

        return Ok(farm);
    }

    [HttpPost]
    public async Task<IActionResult> CreateFarm(CreateFarmDto dto)
    {
        var farm = await _farmService.CreateFarmAsync(UserId, dto);
        return Ok(farm);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateFarm(UpdateFarmDto dto)
    {
        var farm = await _farmService.UpdateFarmAsync(UserId, dto);

        return Ok(farm);

    }
}
