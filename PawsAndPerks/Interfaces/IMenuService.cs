using System;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Interfaces;

public interface IMenuService
{
    public Task<MenuItem?> GetMenuItemByIdAsync(int id);

    public Task<List<MenuItem>> GetAllMenuItemsAsync();

    public Task<MenuItem> AddMenuItemAsync(MenuItem menuItem);

    public Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem);

    public Task<MenuItem> DeleteMenuItemAsync(int id);
}
