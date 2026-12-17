namespace PawsAndPerks.Models.Animals;

public abstract class Animal
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Age { get; set; }
    public required string Breed { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime? ScheduledMeeting { get; set; }
    public string? VisitorName { get; set; }
}
