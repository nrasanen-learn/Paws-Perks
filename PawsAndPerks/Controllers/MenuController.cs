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

    // Display create form
    public IActionResult Create()
    {
        return View();
    }

    // Process create form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuItem menuItem)
    {
        if (!ModelState.IsValid)
            return View(menuItem);

        await _menuService.AddMenuItemAsync(menuItem);
        return RedirectToAction(nameof(Index));
    }

    // Display edit form
    public async Task<IActionResult> Edit(int id)
    {
        var menuItem = await _menuService.GetMenuItemByIdAsync(id);

        if (menuItem == null)
            return NotFound();

        return View(menuItem);
    }

    // Process edit form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MenuItem menuItem)
    {
        if (!ModelState.IsValid)
            return View(menuItem);

        await _menuService.UpdateMenuItemAsync(menuItem);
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
