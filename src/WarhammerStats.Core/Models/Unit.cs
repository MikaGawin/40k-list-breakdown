namespace WarhammerStats.Core.Models;

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int ArmyId { get; set; }
    public Army Army { get; set; } = null!;

    public ICollection<UnitOption> Options { get; set; } = new List<UnitOption>();
}