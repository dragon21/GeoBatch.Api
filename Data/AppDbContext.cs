using Microsoft.EntityFrameworkCore;
using GeoBatch.Api.Entities;

namespace GeoBatch.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<GeoLookup> GeoLookups => Set<GeoLookup>();
    public DbSet<BatchJob> BatchJobs => Set<BatchJob>();
    public DbSet<BatchItem> BatchItems => Set<BatchItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BatchItem>()
            .HasOne(i => i.BatchJob)
            .WithMany(j => j.Items)
            .HasForeignKey(i => i.BatchJobId);

        modelBuilder.Entity<BatchItem>()
            .HasOne(i => i.GeoLookup)
            .WithMany()
            .HasForeignKey(i => i.GeoLookupId);

        modelBuilder.Entity<GeoLookup>()
            .HasIndex(g => g.Ip);
    }
}
