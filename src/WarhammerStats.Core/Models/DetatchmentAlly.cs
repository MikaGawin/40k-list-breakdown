namespace WarhammerStats.Core.Models;

public class DetachmentAlly
{
    public int Id { get; set; }

    public int DetachmentId { get; set; }
    public Detachment Detachment { get; set; } = null!;

    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
}