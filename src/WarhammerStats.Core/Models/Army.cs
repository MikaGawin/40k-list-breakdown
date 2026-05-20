namespace WarhammerStats.Core.Models;

public class Army
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Unit> Units { get; set; } = new List<Unit>();
    public ICollection<Detachment> Detachments { get; set; } = new List<Detachment>();
    public ICollection<ArmyAlly> Allies { get; set; } = new List<ArmyAlly>();
}