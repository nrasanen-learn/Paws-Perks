namespace PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Animals;

// this is a temporary interface for the animal repository. 
// I will migrate these methods into smaller interfaces to comply with the ISP SOLID design principle.
public interface IAnimalRepository
{
    public Task<Animal?> GetAnimalByIdAsync(int id);
    public Task<List<Animal>> GetAllAnimalsAsync();
    public Task<Animal> AddAnimalAsync(Animal animal);
    public Task<Animal> UpdateAnimalAsync(Animal animal);
    public Task<Animal> DeleteAnimalAsync(int id);
}
