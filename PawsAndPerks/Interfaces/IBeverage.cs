using System;

namespace PawsAndPerks.Interfaces;

public interface IBeverage
{
    string Name { get; set; }
    double Price { get; set; }
    int Calories { get; set; }
    int Size { get; set; }
    String Description { get; set;}
    String [] Ingredients { get; set;}
}
