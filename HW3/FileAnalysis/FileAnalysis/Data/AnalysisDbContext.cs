using FileAnalysis.Models;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Data;

public class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options) : base(options)
    {
    }


    public DbSet<BuildReport> BuildReports => Set<BuildReport>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BuildReport>(buildReport =>
        {
            buildReport.HasIndex(report => report.AssignmentId);

            buildReport.OwnsMany(report => report.RuleResults, ruleResult =>
            {
                ruleResult.ToJson();
                ruleResult.Property(result => result.Outcome).HasConversion<string>();
            });
        });
    }
}
