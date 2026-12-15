using FileAnalysis.Analysis;
using FileAnalysis.Clients;
using FileAnalysis.Models;
using FileAnalysis.Repositories;

namespace FileAnalysis.Services;

public class ReportService : IReportService
{
    private readonly IFileStoringClient _fileStoringClient;
    private readonly IBuildAnalyzer _buildAnalyzer;
    private readonly IBuildReportRepository _buildReportRepository;
    private readonly ILogger<ReportService> _logger;


    public ReportService(
        IFileStoringClient fileStoringClient,
        IBuildAnalyzer buildAnalyzer,
        IBuildReportRepository buildReportRepository,
        ILogger<ReportService> logger)
    {
        _fileStoringClient = fileStoringClient;
        _buildAnalyzer = buildAnalyzer;
        _buildReportRepository = buildReportRepository;
        _logger = logger;
    }


    public async Task<BuildReport?> CreateReportAsync(Guid artifactId, string studentName, string assignmentId)
    {
        byte[]? submissionContent = await _fileStoringClient.DownloadArtifactContentAsync(artifactId);
        if (submissionContent is null)
        {
            _logger.LogWarning("Artifact {ArtifactId} was not found in File Storing Service", artifactId);
            return null;
        }

        AnalysisResult analysisResult = _buildAnalyzer.Analyze(submissionContent);

        BuildReport buildReport = new BuildReport
        {
            Id = Guid.NewGuid(),
            ArtifactId = artifactId,
            StudentName = studentName,
            AssignmentId = assignmentId,
            IsSuccessful = analysisResult.IsSuccessful,
            Summary = analysisResult.Summary,
            RuleResults = analysisResult.RuleResults,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _buildReportRepository.AddAsync(buildReport);

        _logger.LogInformation(
            "Created report {ReportId} for artifact {ArtifactId} ({StudentName}, {AssignmentId}): {Summary}",
            buildReport.Id, artifactId, studentName, assignmentId, buildReport.Summary);

        return buildReport;
    }


    public async Task<BuildReport?> GetByIdAsync(Guid reportId)
    {
        return await _buildReportRepository.GetByIdAsync(reportId);
    }


    public async Task<List<BuildReport>> GetLatestReportsForAssignmentAsync(string assignmentId)
    {
        List<BuildReport> assignmentReports = await _buildReportRepository.GetByAssignmentIdAsync(assignmentId);

        return assignmentReports
            .GroupBy(report => report.StudentName)
            .Select(studentReports => studentReports.OrderByDescending(report => report.CreatedAtUtc).First())
            .OrderBy(report => report.StudentName)
            .ToList();
    }
}
