using Microsoft.AspNetCore.Mvc;
namespace PawsAndPerks.Controllers;

public class InventoryController : Controller
{
    public IActionResult Index() => View();
}
