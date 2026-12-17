using System;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Interfaces;

public interface IOrderService
{
    public Task<Order?> GetOrderByIdAsync(int id);

    public Task<List<Order>> GetAllOrdersAsync();

    public Task<Order> AddOrderAsync(Order order);

    public Task<Order> UpdateOrderAsync(Order order);

    public Task<Order> DeleteOrderAsync(int id);

    public Task<Order> PlaceOrderAsync(Order order);

    public Task<Order> CancelOrderAsync(int id);
}
