using FlowerShop.Extensions;
using FlowerShop.Models;
using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class FlowersApiController : ControllerBase
{
    private readonly IFlowerService _flowerService;

    public FlowersApiController(IFlowerService flowerService)
    {
        _flowerService = flowerService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search, [FromQuery] string? sortBy, [FromQuery] bool ascending = true)
    {
        var flowers = await _flowerService.GetIndexDataAsync(search, sortBy, ascending);
        return Ok(new { success = true, data = flowers });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var flower = await _flowerService.GetDetailsAsync(id);
        if (flower == null)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Flower not found.",
                    code = ApiErrorCodes.FLOWER_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        return Ok(new { success = true, data = flower });
    }

    [HttpPost]
    [ApiAuthorize(Role = "Admin")]
    public async Task<IActionResult> Create([FromBody] Flower flower)
    {
        if (flower == null || !ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Invalid flower data.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        await _flowerService.CreateAsync(flower);
        return StatusCode(StatusCodes.Status201Created, new { success = true, data = flower });
    }

    [HttpPut("{id}")]
    [ApiAuthorize(Role = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Flower flower)
    {
        if (flower == null || id != flower.Id || !ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Invalid flower data or ID mismatch.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        var updated = await _flowerService.UpdateAsync(id, flower);
        if (!updated)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Flower not found.",
                    code = ApiErrorCodes.FLOWER_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        return Ok(new { success = true, data = flower });
    }

    [HttpDelete("{id}")]
    [ApiAuthorize(Role = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var flower = await _flowerService.GetDetailsAsync(id);
        if (flower == null)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Flower not found.",
                    code = ApiErrorCodes.FLOWER_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        await _flowerService.DeleteAsync(id);
        return Ok(new { success = true, data = true });
    }
}
