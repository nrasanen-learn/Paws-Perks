namespace PawsAndPerks.Repositories;

using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;
public class MenuRepository : IMenuRepository
{
    // this is a temporary List of menu items I'm using for data untill database is implemented.
    private readonly List<MenuItem> _menuItems = new()
    {
        new Beverage
        {
            Id = 1,
            Name = "Fruit Smoothie",
            Price = 4.50m,
            Description = "Tropical fruit with milk and vanilla.",
            ImageUrl = "",
            Allergens = new() { "Milk" },
            Ingredients = new() { "Fruit", "Milk", "Vanilla" },
            Calories = 190,
            Size = "Medium",
            IsHot = true,
            HasCaffine = true,
            ContainsLactose = true
        },
        new FoodItem
        {
            Id = 2,
            Name = "Blueberry Muffin",
            Price = 3.25m,
            Description = "A freshly baked muffin.",
            ImageUrl = "",
            Allergens = new() { "Wheat", "Eggs" },
            Ingredients = new() { "Flour", "Blueberries", "Eggs" },
            Calories = 320,
            IsVegetarian = true,
            IsVegan = false
        }
    };
    private int _nextId = 3;

    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        return await Task.FromResult(_menuItems.FirstOrDefault(Item => Item.Id == id));
    }

    public async Task<List<MenuItem>> GetAllMenuItemsAsync()
    {
        return await Task.FromResult(_menuItems);
    }

    public Task<MenuItem> AddMenuItemAsync(MenuItem menuItem)
    {
        menuItem.Id = _nextId++;

        _menuItems.Add(menuItem);

        return Task.FromResult(menuItem);
    }

    public async Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem)
    {
        var existingItem = _menuItems.FirstOrDefault(Item => Item.Id == menuItem.Id);

        if (existingItem == null)
        {
            throw new Exception($"The menu item with the id {menuItem.Id} not found.");
        }

        int index = _menuItems.IndexOf(existingItem);
        _menuItems[index] = menuItem;

        return await Task.FromResult(menuItem);
    }

    public async Task<MenuItem> DeleteMenuItemAsync(int id)
    {
        var deleteItem = _menuItems.FirstOrDefault(Item => Item.Id == id);
        if (deleteItem == null)
        {
            throw new Exception($"The menu item with the id {id} not found.");
        }
        _menuItems.Remove(deleteItem);
        return await Task.FromResult(deleteItem);
    }
}
