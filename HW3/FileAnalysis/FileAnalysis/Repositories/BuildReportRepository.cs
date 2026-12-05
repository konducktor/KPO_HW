using FileAnalysis.Data;
using FileAnalysis.Models;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Repositories;

public class BuildReportRepository : IBuildReportRepository
{
    private readonly AnalysisDbContext _dbContext;


    public BuildReportRepository(AnalysisDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    public async Task AddAsync(BuildReport buildReport)
    {
        _dbContext.BuildReports.Add(buildReport);
        await _dbContext.SaveChangesAsync();
    }


    public async Task<BuildReport?> GetByIdAsync(Guid reportId)
    {
        return await _dbContext.BuildReports.FindAsync(reportId);
    }


    public async Task<List<BuildReport>> GetByAssignmentIdAsync(string assignmentId)
    {
        return await _dbContext.BuildReports
            .Where(report => report.AssignmentId == assignmentId)
            .ToListAsync();
    }
}
