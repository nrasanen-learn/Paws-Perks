using PawsAndPerks.Models.Animals;

namespace PawsAndPerks.Interfaces;

public interface IAnimalService
{
    public Task<Animal?> GetAnimalByIdAsync(int id);

    public Task<List<Animal>> GetAllAnimalsAsync();

    public Task<Animal> AddAnimalAsync(Animal animal);

    public Task<Animal> UpdateAnimalAsync(Animal animal);

    public Task<Animal> DeleteAnimalAsync(int id);

    public Task<Animal> ScheduleAnimalMeetingAsync(int animalId, DateTime meetingTime, string visitorName);
}
