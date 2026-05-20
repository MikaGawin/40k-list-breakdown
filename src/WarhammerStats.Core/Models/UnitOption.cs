namespace WarhammerStats.Core.Models;

public class UnitOption
{
    public int Id { get; set; }
    public string Size { get; set; } = string.Empty;
    public int Points { get; set; }

    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
}