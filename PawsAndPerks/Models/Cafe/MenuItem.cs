namespace PawsAndPerks.Models.Cafe;

public abstract class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public List<string> Allergens { get; set; }
    public List<string> Ingredients { get; set; }
    public int Calories { get; set; }
}
