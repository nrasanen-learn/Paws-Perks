namespace PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

// this is a temporary interface for the menu item repository. 
// I will migrate these methods into smaller interfaces to comply with the ISP SOLID design principle.
public interface IMenuRepository
{
    public Task<MenuItem?> GetMenuItemByIdAsync(int Id);
    public Task<List<MenuItem>> GetAllMenuItemsAsync();
    public Task<MenuItem> AddMenuItemAsync(MenuItem menuItem);
    public Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem);
    public Task<MenuItem> DeleteMenuItemAsync(int Id);
}
