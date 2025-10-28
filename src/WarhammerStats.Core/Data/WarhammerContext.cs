using Microsoft.EntityFrameworkCore;
using WarhammerStats.Core.Models;

namespace WarhammerStats.Core.Data;

public class WarhammerContext : DbContext
{
    public DbSet<Army> Armies => Set<Army>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<UnitOption> UnitOptions => Set<UnitOption>();
    public DbSet<Detachment> Detachments => Set<Detachment>();
    public DbSet<Enhancement> Enhancements => Set<Enhancement>();
    public DbSet<ArmyAlly> ArmyAllies => Set<ArmyAlly>();
    public DbSet<DetachmentAlly> DetachmentAllies => Set<DetachmentAlly>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5435;Database=warhammer;Username=postgres;Password=postgres"
        );
      }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ArmyAlly>()
            .HasOne(a => a.Army)
            .WithMany(a => a.Allies)
            .HasForeignKey(a => a.ArmyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ArmyAlly>()
            .HasOne(a => a.AlliedArmy)
            .WithMany()
            .HasForeignKey(a => a.AlliedArmyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
