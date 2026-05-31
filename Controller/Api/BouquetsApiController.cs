using FlowerShop.Extensions;
using FlowerShop.Models;
using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class BouquetsApiController : ControllerBase
{
    private readonly IBouquetService _bouquetService;

    public BouquetsApiController(IBouquetService bouquetService)
    {
        _bouquetService = bouquetService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search)
    {
        var bouquets = await _bouquetService.GetIndexDataAsync(search);
        return Ok(new { success = true, data = bouquets });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var bouquet = await _bouquetService.GetDetailsAsync(id);
        if (bouquet == null)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Bouquet not found.",
                    code = ApiErrorCodes.BOUQUET_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        return Ok(new { success = true, data = bouquet });
    }

    public class CreateBouquetRequest
    {
        public Bouquet Bouquet { get; set; } = null!;
        public List<int>? FlowerIds { get; set; }
        public List<int>? Quantities { get; set; }
    }

    [HttpPost]
    [ApiAuthorize(Role = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateBouquetRequest request)
    {
        if (request == null || request.Bouquet == null || !ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Invalid bouquet data.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var flowerIds = request.FlowerIds ?? new List<int>();
        var quantities = request.Quantities ?? new List<int>();

        var id = await _bouquetService.CreateAsync(request.Bouquet, flowerIds, quantities);
        var created = await _bouquetService.GetDetailsAsync(id);

        return StatusCode(StatusCodes.Status201Created, new { success = true, data = created });
    }

    [HttpPut("{id}")]
    [ApiAuthorize(Role = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Bouquet bouquet)
    {
        if (bouquet == null || id != bouquet.Id || !ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Invalid bouquet data or ID mismatch.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        var updated = await _bouquetService.UpdateAsync(id, bouquet);
        if (!updated)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Bouquet not found.",
                    code = ApiErrorCodes.BOUQUET_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        return Ok(new { success = true, data = bouquet });
    }

    [HttpDelete("{id}")]
    [ApiAuthorize(Role = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var bouquet = await _bouquetService.GetDetailsAsync(id);
        if (bouquet == null)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Bouquet not found.",
                    code = ApiErrorCodes.BOUQUET_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }
        await _bouquetService.DeleteAsync(id);
        return Ok(new { success = true, data = true });
    }
}
