using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Animals;

namespace PawsAndPerks.Repositories;

public class AnimalRepository : IAnimalRepository
{
     // this is a temporary List of animals I'm using for data untill database is implemented.
    private readonly List<Animal> _animals = new();

    public async Task<Animal?> GetAnimalByIdAsync(int id)
    {
        return await Task.FromResult(_animals.FirstOrDefault(animal => animal.Id == id));
    }

    public async Task<List<Animal>> GetAllAnimalsAsync()
    {
        return await Task.FromResult(_animals);   
    }

    public async Task<Animal> AddAnimalAsync(Animal animal)
    {
        _animals.Add(animal);
        return await Task.FromResult(animal);
    }

    public async Task<Animal> UpdateAnimalAsync(Animal animal)
    {
        var existingAnimal = _animals.FirstOrDefault(a => a.Id == animal.Id);

        if (existingAnimal == null)
        {
            throw new Exception($"Animal with the id {animal.Id} not found.");
        }

        int index = _animals.IndexOf(existingAnimal);
        _animals[index] = animal;

        return await Task.FromResult(animal);
    }
    
    public async Task<Animal> DeleteAnimalAsync(int id)
    {
        var deleteAnimal = _animals.FirstOrDefault(animal => animal.Id == id);
        if (deleteAnimal == null)
        {
            throw new Exception($"Animal with the id {id} not found.");
        }
        _animals.Remove(deleteAnimal);
        return await Task.FromResult(deleteAnimal);
    }
}
