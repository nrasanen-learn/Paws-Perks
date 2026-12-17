namespace PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

// this is a temporary interface for the order repository. 
// I will migrate these methods into smaller interfaces to comply with the ISP SOLID design principle.
public interface IOrderRepository
{
    public Task<Order> getOrderByIdAsync(int Id);
    public Task<List<Order>> getAllOrdersAsync();
    public Task<Order> addOrderAsync(Order order);
    public Task<Order> updateOrderAsync(Order order);
    public Task<Order> deleteOrderAsync(int Id);
}
