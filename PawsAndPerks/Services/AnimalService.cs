using System.Reflection.Metadata.Ecma335;
using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Animals;

namespace PawsAndPerks.Services;

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _animalRepository;

    // Constructor injection
    public AnimalService(IAnimalRepository animalRepository)
    {
        _animalRepository = animalRepository;
    }

    public Task<Animal?> GetAnimalByIdAsync(int id)
    {
        return _animalRepository.GetAnimalByIdAsync(id);
    }

    public Task<List<Animal>> GetAllAnimalsAsync()
    {
        return _animalRepository.GetAllAnimalsAsync();
    }

    public Task<Animal> AddAnimalAsync(Animal animal)
    {
        return _animalRepository.AddAnimalAsync(animal);
    }

    public Task<Animal> UpdateAnimalAsync(Animal animal)
    {
        return _animalRepository.UpdateAnimalAsync(animal);
    }

    public Task<Animal> DeleteAnimalAsync(int id)
    {
        return _animalRepository.DeleteAnimalAsync(id);
    }

    public async Task<Animal> ScheduleAnimalMeetingAsync(int animalId, DateTime meetingTime, string visitorName)
    {
        var animal = await _animalRepository.GetAnimalByIdAsync(animalId);

        if (animal == null)
        {
            throw new Exception($"Animal with ID {animalId} not found.");
        }

        if (meetingTime <= DateTime.Now)
        {
            throw new Exception("Meeting must be scheduled for a future date.");
        }

        animal.ScheduledMeeting = meetingTime;
        animal.VisitorName = visitorName;

        return await _animalRepository.UpdateAnimalAsync(animal);
    }

    Task<Animal> IAnimalService.ScheduleAnimalMeetingAsync(int animalId, DateTime meetingTime, string visitorName)
    {
        return ScheduleAnimalMeetingAsync(animalId, meetingTime, visitorName);
    }
}
