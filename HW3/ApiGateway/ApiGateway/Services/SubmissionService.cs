using ApiGateway.Clients;
using ApiGateway.Contracts;

namespace ApiGateway.Services;

public class SubmissionService : ISubmissionService
{
    private readonly IFileStoringClient _fileStoringClient;
    private readonly IFileAnalysisClient _fileAnalysisClient;
    private readonly ILogger<SubmissionService> _logger;


    public SubmissionService(IFileStoringClient fileStoringClient, IFileAnalysisClient fileAnalysisClient, ILogger<SubmissionService> logger)
    {
        _fileStoringClient = fileStoringClient;
        _fileAnalysisClient = fileAnalysisClient;
        _logger = logger;
    }


    public async Task<SubmissionResponse> SubmitAsync(string studentName, string assignmentId, string fileName, Stream fileContent)
    {
        ArtifactResponse artifact = await _fileStoringClient.UploadAsync(studentName, assignmentId, fileName, fileContent);

        BuildReportResponse report = await CreateReportForStoredArtifactAsync(artifact);

        _logger.LogInformation(
            "Submission from {StudentName} for {AssignmentId} stored as {ArtifactId}, report {ReportId}: {Summary}",
            studentName, assignmentId, artifact.Id, report.Id, report.Summary);

        return new SubmissionResponse
        {
            Artifact = artifact,
            Report = report
        };
    }


    private async Task<BuildReportResponse> CreateReportForStoredArtifactAsync(ArtifactResponse artifact)
    {
        BuildReportResponse? report;

        try
        {
            report = await _fileAnalysisClient.CreateReportAsync(artifact.Id, artifact.StudentName, artifact.AssignmentId);
        }
        catch (ServiceUnavailableException exception)
        {
            _logger.LogError(exception, "Artifact {ArtifactId} was stored, but its analysis failed", artifact.Id);
            throw new AnalysisFailedException(artifact.Id, exception.Message, exception);
        }

        if (report is null)
        {
            _logger.LogError("Artifact {ArtifactId} was stored, but File Analysis Service could not find it", artifact.Id);
            throw new AnalysisFailedException(artifact.Id, $"File Analysis Service could not find artifact '{artifact.Id}'");
        }

        return report;
    }
}
