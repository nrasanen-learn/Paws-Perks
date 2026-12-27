using Microsoft.AspNetCore.Mvc;
using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PawsAndPerks.Controllers;

public class OrderController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IMenuService _menuService;

    public OrderController(IOrderService orderService, IMenuService menuService)
    {
        _orderService = orderService;
        _menuService = menuService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // Display create form
    [HttpGet]
    public async Task<IActionResult> CreateOrder()
    {
        await LoadMenuItems();
        return View("CreateOrder");
    }

    // Process create form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrder(OrderFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadMenuItems();
            return View("CreateOrder", model);
        }

        var menuItem = await _menuService.GetMenuItemByIdAsync(model.MenuItemId);

        if (menuItem == null)
            return NotFound();

        var order = new Order
        {
            OrderDate = DateTime.Now,
            Items = new List<OrderItem>
        {
            new OrderItem
            {
                MenuItem = menuItem,
                Quantity = model.Quantity,
                UnitPrice = menuItem.Price
            }
        }
        };

        await _orderService.AddOrderAsync(order);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
            return NotFound();

        // Get the existing order item
        var orderItem = order.Items.FirstOrDefault();

        if (orderItem == null)
            return NotFound();

        // Convert the order into a form view model
        var model = new OrderFormViewModel
        {
            OrderId = order.Id,
            MenuItemId = orderItem.MenuItem.Id,
            Quantity = orderItem.Quantity
        };

        await LoadMenuItems();

        return View("EditOrder", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(OrderFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadMenuItems();
            return View("EditOrder", model);
        }

        // Find the existing order
        var order = await _orderService.GetOrderByIdAsync(model.OrderId);

        if (order == null)
            return NotFound();

        // Find the selected menu item
        var menuItem = await _menuService.GetMenuItemByIdAsync(model.MenuItemId);

        if (menuItem == null)
            return NotFound();

        // Update the existing order item
        var orderItem = order.Items.FirstOrDefault();

        if (orderItem == null)
            return NotFound();

        orderItem.MenuItem = menuItem;
        orderItem.Quantity = model.Quantity;
        orderItem.UnitPrice = menuItem.Price;

        await _orderService.UpdateOrderAsync(order);

        return RedirectToAction(nameof(Index));
    }

    // Delete order
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _orderService.DeleteOrderAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // Place an order
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Place(Order order)
    {
        if (!ModelState.IsValid)
            return View("CreateOrder", order);

        await _orderService.PlaceOrderAsync(order);

        return RedirectToAction(nameof(Index));
    }

    // Cancel an order
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
            return NotFound();

        await _orderService.CancelOrderAsync(id);

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadMenuItems()
    {
        var menuItems = await _menuService.GetAllMenuItemsAsync();

        Console.WriteLine($"Number of menu items: {menuItems.Count}");

        foreach (var item in menuItems)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}");
        }

        ViewBag.MenuItems = new SelectList(
            menuItems,
            "Id",
            "Name"
        );
    }
}
