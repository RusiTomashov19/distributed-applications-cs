using FishingManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<WaterBody> WaterBodies { get; set; }
    public DbSet<Angler> Anglers { get; set; }
    public DbSet<FishingTrip> FishingTrips { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<FishingTrip>()
            .HasOne(t => t.Angler)
            .WithMany(a => a.FishingTrips)
            .HasForeignKey(t => t.AnglerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<FishingTrip>()
            .HasOne(t => t.WaterBody)
            .WithMany(w => w.FishingTrips)
            .HasForeignKey(t => t.WaterBodyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}