using FileAnalysis.Contracts;
using FileAnalysis.Models;
using FileAnalysis.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysis.Controllers;

[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;


    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }


    [HttpPost("reports")]
    public async Task<ActionResult<BuildReportResponse>> Create(CreateReportRequest request)
    {
        Guid artifactId = request.ArtifactId!.Value;

        BuildReport? buildReport = await _reportService.CreateReportAsync(artifactId, request.StudentName, request.AssignmentId);
        if (buildReport is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Artifact not found",
                detail: $"Artifact '{artifactId}' does not exist in File Storing Service");
        }

        BuildReportResponse response = BuildReportResponse.FromBuildReport(buildReport);
        return CreatedAtAction(nameof(GetById), new { reportId = buildReport.Id }, response);
    }


    [HttpGet("reports/{reportId:guid}")]
    public async Task<ActionResult<BuildReportResponse>> GetById(Guid reportId)
    {
        BuildReport? buildReport = await _reportService.GetByIdAsync(reportId);
        if (buildReport is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Report not found",
                detail: $"Report '{reportId}' does not exist");
        }

        return BuildReportResponse.FromBuildReport(buildReport);
    }


    [HttpGet("assignments/{assignmentId}/reports")]
    public async Task<ActionResult<List<BuildReportResponse>>> GetLatestForAssignment(string assignmentId)
    {
        List<BuildReport> latestReports = await _reportService.GetLatestReportsForAssignmentAsync(assignmentId);

        return latestReports.Select(BuildReportResponse.FromBuildReport).ToList();
    }
}
