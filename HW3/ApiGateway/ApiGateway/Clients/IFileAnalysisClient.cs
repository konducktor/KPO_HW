using ApiGateway.Contracts;

namespace ApiGateway.Clients;

public interface IFileAnalysisClient
{
    Task<BuildReportResponse?> CreateReportAsync(Guid artifactId, string studentName, string assignmentId);

    Task<BuildReportResponse?> GetReportAsync(Guid reportId);

    Task<List<BuildReportResponse>> GetLatestReportsForAssignmentAsync(string assignmentId);
}
