using Microsoft.AspNetCore.Mvc;
using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Animals;

namespace PawsAndPerks.Controllers;

public class AnimalController : Controller
{
    private readonly IAnimalService _animalService;

    public AnimalController(IAnimalService animalService)
    {
        _animalService = animalService;
    }

    public async Task<IActionResult> Index()
    {
        var animals = await _animalService.GetAllAnimalsAsync();
        return View(animals);
    }

    public async Task<IActionResult> Details(int id)
    {
        var animal = await _animalService.GetAnimalByIdAsync(id);

        if (animal == null)
            return NotFound();

        return View(animal);
    }

    // Display Dog form
    [HttpGet]
    public IActionResult CreateDog()
    {
        return View("CreateDog");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDog(Dog dog)
    {
        if (!ModelState.IsValid)
            return View("CreateDog", dog);

        await _animalService.AddAnimalAsync(dog);

        TempData["SuccessMessage"] = $"{dog.Name} was successfully added!";

        return RedirectToAction(nameof(Index));
    }

    // Display Cat form
    [HttpGet]
    public IActionResult CreateCat()
    {
        return View("CreateCat");
    }

    // Process Cat form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCat(Cat cat)
    {
        if (!ModelState.IsValid)
            return View("CreateCat", cat);

        await _animalService.AddAnimalAsync(cat);

        return RedirectToAction(nameof(Index));
    }

    // Display Dog edit form
    [HttpGet]
    public async Task<IActionResult> EditDog(int id)
    {
        var animal = await _animalService.GetAnimalByIdAsync(id);

        if (animal == null)
            return NotFound();

        if (animal is not Dog dog)
            return BadRequest();

        return View(dog);
    }

    // Process Dog edit form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDog(Dog dog)
    {
        if (!ModelState.IsValid)
            return View(dog);

        await _animalService.UpdateAnimalAsync(dog);

        return RedirectToAction(nameof(Index));
    }

    // Display Dog edit form
    [HttpGet]
    public async Task<IActionResult> EditCat(int id)
    {
        var animal = await _animalService.GetAnimalByIdAsync(id);

        if (animal == null)
            return NotFound();

        if (animal is not Cat cat)
            return BadRequest();

        return View(cat);
    }

    // Process Dog edit form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCat(Cat cat)
    {
        if (!ModelState.IsValid)
            return View(cat);

        await _animalService.UpdateAnimalAsync(cat);

        return RedirectToAction(nameof(Index));
    }

    // Delete animal
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _animalService.DeleteAnimalAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // Display scheduling form
    public async Task<IActionResult> Scheduling(int id)
    {
        var animal = await _animalService.GetAnimalByIdAsync(id);

        if (animal == null)
            return NotFound();

        return View(animal);
    }

    // Process scheduling form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Scheduling(int id, string visitorName, DateTime meetingTime)
    {
        var animal = await _animalService.ScheduleAnimalMeetingAsync(id, meetingTime, visitorName);

        return RedirectToAction(nameof(Details), new { id = animal.Id });
    }
}
