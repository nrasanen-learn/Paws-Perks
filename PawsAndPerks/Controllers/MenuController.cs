using Microsoft.AspNetCore.Mvc;
using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Controllers;

public class MenuController : Controller
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    public async Task<IActionResult> Index()
    {
        var menuItems = await _menuService.GetAllMenuItemsAsync();

        return View(menuItems);
    }

    public async Task<IActionResult> Details(int id)
    {
        var menuItem = await _menuService.GetMenuItemByIdAsync(id);

        if (menuItem == null)
        {
            return NotFound();
        }

        return View(menuItem);
    }

    [HttpGet]
    public IActionResult CreateFoodItem()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFoodItem(FoodItem foodItem)
    {
        if (!ModelState.IsValid)
            return View(foodItem);

        await _menuService.AddMenuItemAsync(foodItem);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult CreateBeverage()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBeverage(Beverage beverage)
    {
        if (!ModelState.IsValid)
            return View(beverage);

        await _menuService.AddMenuItemAsync(beverage);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditFoodItem(int id)
    {
        var menuItem = await _menuService.GetMenuItemByIdAsync(id);

        if (menuItem == null)
            return NotFound();

        if (menuItem is not FoodItem foodItem)
            return BadRequest();

        return View(foodItem);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFoodItem(FoodItem foodItem)
    {
        if (!ModelState.IsValid)
            return View(foodItem);

        await _menuService.UpdateMenuItemAsync(foodItem);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditBeverage(int id)
    {
        var menuItem = await _menuService.GetMenuItemByIdAsync(id);

        if (menuItem == null)
            return NotFound();

        if (menuItem is not Beverage beverage)
            return BadRequest();

        return View(beverage);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBeverage(Beverage beverage)
    {
        if (!ModelState.IsValid)
            return View(beverage);

        await _menuService.UpdateMenuItemAsync(beverage);

        return RedirectToAction(nameof(Index));
    }

    // Delete menu item
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _menuService.DeleteMenuItemAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
