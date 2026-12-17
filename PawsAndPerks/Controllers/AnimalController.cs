using Microsoft.AspNetCore.Mvc;
namespace PawsAndPerks.Controllers;

public class AnimalController : Controller
{
    public IActionResult Index() => View();
}
