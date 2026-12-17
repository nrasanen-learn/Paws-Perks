using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;

    // Constructor injection
    public MenuService(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        return _menuRepository.GetMenuItemByIdAsync(id);
    }

    public Task<List<MenuItem>> GetAllMenuItemsAsync()
    {
        return _menuRepository.GetAllMenuItemsAsync();
    }

    public Task<MenuItem> AddMenuItemAsync(MenuItem menuItem)
    {
        return _menuRepository.AddMenuItemAsync(menuItem);
    }

    public Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem)
    {
        return _menuRepository.UpdateMenuItemAsync(menuItem);
    }

    public Task<MenuItem> DeleteMenuItemAsync(int id)
    {
        return _menuRepository.DeleteMenuItemAsync(id);
    }
}
