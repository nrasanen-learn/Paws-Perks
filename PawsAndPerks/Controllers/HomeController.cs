using Microsoft.AspNetCore.Mvc;

namespace PawsAndPerks.Controllers;

public class HomeController : Controller
{
     // Main landing page
    public IActionResult Index()
    {
        return View();
    }

    // Information about the cafe
    public IActionResult About()
    {
        return View();
    }

    // Privacy information
    public IActionResult Privacy()
    {
        return View();
    }
}
