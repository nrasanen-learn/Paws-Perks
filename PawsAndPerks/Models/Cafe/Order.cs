namespace PawsAndPerks.Models.Cafe;

public class Order
{
    public int Id { get; set; }
    public List<OrderItem> Items { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}

public enum OrderStatus 
{
    Pending, 
    Placed, 
    Preparing, 
    Completed, 
    Cancelled
}
