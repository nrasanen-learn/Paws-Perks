namespace PawsAndPerks.Repositories;
using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;
public class OrderRepository : IOrderRepository
{ 
    // this is a temporary List of menu items I'm using for data untill database is implemented.
    private readonly List<Order> _orders = new();

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await Task.FromResult(_orders.FirstOrDefault(order => order.Id == id));
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await Task.FromResult(_orders);
    }

    public async Task<Order> AddOrderAsync(Order order)
    {
        _orders.Add(order);
        return await Task.FromResult(order);
    }

    public async Task<Order> UpdateOrderAsync(Order order)
    {
        var existingOrder = _orders.FirstOrDefault(o => o.Id == order.Id);

        if (existingOrder == null)
        {
            throw new Exception($"The order with the id {order.Id} not found.");
        }

        int index = _orders.IndexOf(existingOrder);
        _orders[index] = order;

        return await Task.FromResult(order);
    }

    public async Task<Order> DeleteOrderAsync(int id)
    {
        var deleteOrder = _orders.FirstOrDefault(order => order.Id == id);

        if (deleteOrder == null)
        {
            throw new Exception($"The order with the id {id} not found.");
        }

        _orders.Remove(deleteOrder);
        return await Task.FromResult(deleteOrder);
    }
}
