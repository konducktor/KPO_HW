using FileAnalysis.Models;

namespace FileAnalysis.Repositories;

public interface IBuildReportRepository
{
    Task AddAsync(BuildReport buildReport);

    Task<BuildReport?> GetByIdAsync(Guid reportId);

    Task<List<BuildReport>> GetByAssignmentIdAsync(string assignmentId);
}
