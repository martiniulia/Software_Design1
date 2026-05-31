using FlowerShop.Models;
using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FlowerShop.Controllers;
public class FlowersController : Controller
{
    private readonly IFlowerService _flowerService;
    private readonly Microsoft.Extensions.Localization.IStringLocalizer<SharedResource> _localizer;

    public FlowersController(IFlowerService flowerService, Microsoft.Extensions.Localization.IStringLocalizer<SharedResource> localizer)
    {
        _flowerService = flowerService;
        _localizer = localizer;
    }
    private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";
    private bool CanManageFlowers() => IsAdmin();

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? sortBy, bool ascending = true)
    {
        try
        {
            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;
            ViewBag.Ascending = ascending;
            ViewBag.IsAdmin = IsAdmin();
            ViewBag.CanManage = CanManageFlowers();
            return View(await _flowerService.GetIndexDataAsync(search, sortBy, ascending));
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = _localizer["Errors.ServerError"];
            return View("Error");
        }
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var flower = await _flowerService.GetDetailsAsync(id);
            if (flower == null) return NotFound();
            ViewBag.CanManage = CanManageFlowers();
            return View(flower);
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = _localizer["Errors.ServerError"];
            return RedirectToAction(nameof(Index));
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        if (!CanManageFlowers()) return Forbid();
        ViewBag.Categories = await _flowerService.GetCategoriesAsync();
        ViewBag.Florists = await _flowerService.GetFloristsAsync();
        return View(new Flower());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(Flower flower)
    {
        if (!CanManageFlowers()) return Forbid();
        if (ModelState.IsValid)
        {
            try
            {
                await _flowerService.CreateAsync(flower);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = _localizer["Errors.ServerError"];
                return RedirectToAction(nameof(Index));
            }
        }
        ViewBag.Categories = await _flowerService.GetCategoriesAsync();
        ViewBag.Florists = await _flowerService.GetFloristsAsync();
        return View(flower);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        if (!CanManageFlowers()) return Forbid();
        var flower = await _flowerService.GetDetailsAsync(id);
        if (flower == null) return NotFound();
        ViewBag.Categories = await _flowerService.GetCategoriesAsync();
        ViewBag.Florists = await _flowerService.GetFloristsAsync();
        return View(flower);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Flower flower)
    {
        if (!CanManageFlowers()) return Forbid();
        if (id != flower.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                var updated = await _flowerService.UpdateAsync(id, flower);
                if (!updated) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = _localizer["Errors.ServerError"];
                return RedirectToAction(nameof(Index));
            }
        }
        ViewBag.Categories = await _flowerService.GetCategoriesAsync();
        ViewBag.Florists = await _flowerService.GetFloristsAsync();
        return View(flower);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin()) return Forbid();
        try
        {
            await _flowerService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = _localizer["Errors.ServerError"];
            return RedirectToAction(nameof(Index));
        }
    }
}
