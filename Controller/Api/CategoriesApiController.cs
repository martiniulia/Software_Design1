using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class CategoriesApiController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesApiController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var categories = await _categoryService.GetIndexDataAsync(null);
        return Ok(new { success = true, data = categories });
    }
}
