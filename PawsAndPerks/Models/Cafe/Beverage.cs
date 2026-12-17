namespace PawsAndPerks.Models.Cafe;

public class Beverage : MenuItem
{
    public string Size { get; set; }
    public bool IsHot { get; set; }
    public bool HasCaffine { get; set; }
}
