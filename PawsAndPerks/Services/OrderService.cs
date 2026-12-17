namespace PawsAndPerks.Services;

using PawsAndPerks.Interfaces;
using PawsAndPerks.Models.Cafe;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    // Constructor injection
    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public Task<Order?> GetOrderByIdAsync(int id)
    {
        return _orderRepository.GetOrderByIdAsync(id);
    }

    public Task<List<Order>> GetAllOrdersAsync()
    {
        return _orderRepository.GetAllOrdersAsync();
    }

    public Task<Order> AddOrderAsync(Order order)
    {
        return _orderRepository.AddOrderAsync(order);
    }

    public Task<Order> UpdateOrderAsync(Order order)
    {
        return _orderRepository.UpdateOrderAsync(order);
    }

    public Task<Order> DeleteOrderAsync(int id)
    {
        return _orderRepository.DeleteOrderAsync(id);
    }
    
    public async Task<Order> PlaceOrderAsync(Order order)
    {
        if (order.Items == null || !order.Items.Any())
        {
            throw new Exception("Cannot place an empty order.");
        }

        if (order.Items.Any(item => item.Quantity <= 0))
        {
            throw new Exception("Order quantities must be greater than zero.");
        }

        order.Status = OrderStatus.Placed;

        return await _orderRepository.AddOrderAsync(order);
    }

    public async Task<Order> CancelOrderAsync(int id)
    {
        var order = await _orderRepository.GetOrderByIdAsync(id);

        if (order == null)
        {
            throw new Exception("Order not found.");
        }

        order.Status = OrderStatus.Cancelled;

        return await _orderRepository.UpdateOrderAsync(order);
}
}
