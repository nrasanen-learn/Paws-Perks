using System;
using PawsAndPerks.Models.Cafe;

namespace PawsAndPerks.Interfaces;

public interface IOrderService
{
    public void placeOrder();
    public void cancelOrder();
    public void editOrder(Order order);

}
