namespace WarhammerStats.Core.Models;

public class ArmyAlly
{
    public int Id { get; set; }

    public int ArmyId { get; set; }
    public Army Army { get; set; } = null!;

    public int AlliedArmyId { get; set; }
    public Army AlliedArmy { get; set; } = null!;
}