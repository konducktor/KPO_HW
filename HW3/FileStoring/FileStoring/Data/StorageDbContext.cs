using FileStoring.Models;
using Microsoft.EntityFrameworkCore;

namespace FileStoring.Data;

public class StorageDbContext : DbContext
{
    public StorageDbContext(DbContextOptions<StorageDbContext> options) : base(options)
    {
    }


    public DbSet<Artifact> Artifacts => Set<Artifact>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artifact>()
            .HasIndex(artifact => artifact.AssignmentId);
    }
}
