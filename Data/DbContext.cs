using IT_Asset_ManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options) { }

    public DbSet<AssetMaster> AssetMasters { get; set; }
    public DbSet<Challans> Challans { get; set; }
    public DbSet<OpeningEntry> OpeningEntries { get; set; }
    public DbSet<Purchase> Purchases { get; set; }  // <-- new DbSet

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Challans>()
            .HasOne(c => c.Asset)
            .WithMany(a => a.Challans)
            .HasForeignKey(c => c.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OpeningEntry>()
            .HasOne(o => o.Asset)
            .WithMany(a => a.OpeningEntries)
            .HasForeignKey(o => o.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Purchase>()               // <-- new relationship
            .HasOne(p => p.Asset)
            .WithMany(a => a.Purchases)
            .HasForeignKey(p => p.AssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
