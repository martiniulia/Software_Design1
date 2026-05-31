using FlowerShop.Export;
using FlowerShop.Models;
using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ExportApiController : ControllerBase
{
    private readonly IFlowerService _flowerService;
    private readonly ExportStrategyFactory _exportFactory;

    public ExportApiController(IFlowerService flowerService, ExportStrategyFactory exportFactory)
    {
        _flowerService = flowerService;
        _exportFactory = exportFactory;
    }

    [HttpGet("flowers")]
    public async Task<IActionResult> Flowers(
        [FromQuery] string format = "json", 
        [FromQuery] string? sortBy = "Name", 
        [FromQuery] bool sortDir = true, 
        [FromQuery] string? filterField = null, 
        [FromQuery] string? filterValue = null)
    {
        if (string.IsNullOrEmpty(format) || 
            (!format.Equals("json", StringComparison.OrdinalIgnoreCase) && 
             !format.Equals("xml", StringComparison.OrdinalIgnoreCase) && 
             !format.Equals("csv", StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Unsupported format. Supported formats are: json, xml, csv.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var role = HttpContext.Session.GetString("UserRole");
        var isVisitor = string.IsNullOrEmpty(role);

        if (isVisitor)
        {
            filterField = null;
            filterValue = null;
        }

        var search = filterValue;
        if (!string.IsNullOrEmpty(filterField))
        {
            search = filterValue;
        }

        var flowers = await _flowerService.GetIndexDataAsync(search, sortBy, sortDir);

        var dtos = flowers.Select(f => new FlowerExportDto
        {
            Id = f.Id,
            Name = f.Name,
            Price = f.Price,
            Stock = f.StockQuantity,
            CategoryName = f.Category?.Name ?? string.Empty,
            FloristName = f.Florist?.User?.Username ?? string.Empty
        }).ToList();

        var strategy = _exportFactory.GetStrategy(format);
        var bytes = strategy.Export(dtos);

        return File(bytes, strategy.ContentType, $"flowers_{DateTime.Now:yyyy-MM-dd}.{strategy.FileExtension}");
    }
}
