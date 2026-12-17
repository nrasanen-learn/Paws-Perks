using System;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Interfaces;

public interface IOrderService
{
    public Task<Order?> GetOrderByIdAsync(int id);

    public Task<List<Order>> GetAllAnimalsAsync();

    public Task<Order> AddAnimalAsync(Order order);

    public Task<Order> UpdateAnimalAsync(Order order);

    public Task<Order> DeleteAnimalAsync(int id);

    public Task<Order> PlaceOrderAsync(Order order);

    public Task<Order> CancelOrderAsync(int id);
}
