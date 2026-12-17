namespace PawsAndPerks.Models.Cafe;

public class OrderItem
{
    public int Id { get; set; }
    public MenuItem MenuItem { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;
}
