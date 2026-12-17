namespace PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Animals;

// this is a temporary interface for the animal repository. 
// I will migrate these methods into smaller interfaces to comply with the ISP SOLID design principle.
public interface IAnimalRepository
{
    public Task<Animal> getAnimalByIdAsync(int id);
    public Task<List<Animal>> getAllAnimalsAsync();
    public Task<Animal> addAnimalAsync(Animal animal);
    public Task<Animal> updateAnimalAsync(Animal animal);
    public Task<Animal> deleteAnimalAsync(int id);
}
