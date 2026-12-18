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

    // Display create form
    public IActionResult Create()
    {
        return View();
    }

    // Process create form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Animal animal)
    {
        if (!ModelState.IsValid)
            return View(animal);

        await _animalService.AddAnimalAsync(animal);
        return RedirectToAction(nameof(Index));
    }

    // Display edit form
    public async Task<IActionResult> Edit(int id)
    {
        var animal = await _animalService.GetAnimalByIdAsync(id);

        if (animal == null)
            return NotFound();

        return View(animal);
    }

    // Process edit form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Animal animal)
    {
        if (!ModelState.IsValid)
            return View(animal);

        await _animalService.UpdateAnimalAsync(animal);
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
