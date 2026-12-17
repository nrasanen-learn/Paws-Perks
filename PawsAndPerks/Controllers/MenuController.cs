using Microsoft.AspNetCore.Mvc;

namespace PawsAndPerks.Controllers;

public class MenuController : Controller
{
    public IActionResult Index() => View();
}
