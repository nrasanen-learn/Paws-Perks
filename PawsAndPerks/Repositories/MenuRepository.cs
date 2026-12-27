namespace PawsAndPerks.Repositories;

using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;
public class MenuRepository : IMenuRepository
{
    // this is a temporary List of menu items I'm using for data untill database is implemented.
    private readonly List<MenuItem> _menuItems = new();
    private int _nextId = 1;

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
