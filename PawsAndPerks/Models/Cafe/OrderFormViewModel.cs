namespace PawsAndPerks.Models.Cafe;

public class OrderFormViewModel
{
    public int OrderId { get; set; }

    public int MenuItemId { get; set; }

    public int Quantity { get; set; } = 1;
}