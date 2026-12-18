using Microsoft.AspNetCore.Mvc;
using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Controllers;

public class OrderController : Controller
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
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
    public IActionResult Create()
    {
        return View();
    }

    // Process create form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Order order)
    {
        if (!ModelState.IsValid)
            return View(order);

        await _orderService.AddOrderAsync(order);
        return RedirectToAction(nameof(Index));
    }

    // Display edit form
    public async Task<IActionResult> Edit(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    // Process edit form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Order order)
    {
        if (!ModelState.IsValid)
            return View(order);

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
            return View("Create", order);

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
}
