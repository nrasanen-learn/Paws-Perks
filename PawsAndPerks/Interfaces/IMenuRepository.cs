namespace PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

// this is a temporary interface for the menu item repository. 
// I will migrate these methods into smaller interfaces to comply with the ISP SOLID design principle.
public interface IMenuRepository
{
    public Task<MenuItem> getMenuItemByIdAsync(int Id);
    public Task<List<MenuItem>> getAllMenuItemsAsync();
    public Task<MenuItem> addMenuItemAsync(MenuItem menuItem);
    public Task<MenuItem> updateMenuItemAsync(MenuItem menuItem);
    public Task<MenuItem> deleteMenuItemAsync(int Id);
}
