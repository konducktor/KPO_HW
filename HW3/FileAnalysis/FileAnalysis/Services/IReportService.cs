using FileAnalysis.Models;

namespace FileAnalysis.Services;

public interface IReportService
{
    Task<BuildReport?> CreateReportAsync(Guid artifactId, string studentName, string assignmentId);

    Task<BuildReport?> GetByIdAsync(Guid reportId);

    Task<List<BuildReport>> GetLatestReportsForAssignmentAsync(string assignmentId);
}
