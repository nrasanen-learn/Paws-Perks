using Microsoft.AspNetCore.Mvc;

namespace PawsAndPerks.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
