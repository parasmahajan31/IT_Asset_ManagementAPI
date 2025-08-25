namespace IT_Asset_ManagementAPI.Data
{
    using IT_Asset_ManagementAPI.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Reflection.Emit;

   

    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options) { }

        public DbSet<AssetMaster> AssetMasters { get; set; }
        public DbSet<Challans> Challans { get; set; }
        public DbSet<OpeningEntry> OpeningEntries { get; set; }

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
        }
    }


}
