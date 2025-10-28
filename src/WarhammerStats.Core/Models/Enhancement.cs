namespace WarhammerStats.Core.Models;

public class Enhancement
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Points { get; set; }

    public int DetachmentId { get; set; }
    public Detachment Detachment { get; set; } = null!;
}