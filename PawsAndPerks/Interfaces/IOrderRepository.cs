namespace PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

// this is a temporary interface for the order repository. 
// I will migrate these methods into smaller interfaces to comply with the ISP SOLID design principle.
public interface IOrderRepository
{
    public Task<Order?> GetOrderByIdAsync(int Id);
    public Task<List<Order>> GetAllOrdersAsync();
    public Task<Order> AddOrderAsync(Order order);
    public Task<Order> UpdateOrderAsync(Order order);
    public Task<Order> DeleteOrderAsync(int Id);
}
