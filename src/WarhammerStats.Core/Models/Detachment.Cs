namespace WarhammerStats.Core.Models;

public class Detachment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int ArmyId { get; set; }
    public Army Army { get; set; } = null!;

    public ICollection<Enhancement> Enhancements { get; set; } = new List<Enhancement>();
    public ICollection<DetachmentAlly> Allies { get; set; } = new List<DetachmentAlly>();
}