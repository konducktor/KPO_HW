using ApiGateway.Clients;
using ApiGateway.Contracts;
using ApiGateway.Rendering;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IFileAnalysisClient _fileAnalysisClient;
    private readonly IReportsHtmlRenderer _reportsHtmlRenderer;


    public ReportsController(IFileAnalysisClient fileAnalysisClient, IReportsHtmlRenderer reportsHtmlRenderer)
    {
        _fileAnalysisClient = fileAnalysisClient;
        _reportsHtmlRenderer = reportsHtmlRenderer;
    }


    [HttpGet("reports/{reportId:guid}")]
    [ProducesResponseType(typeof(BuildReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<BuildReportResponse>> GetById(Guid reportId)
    {
        BuildReportResponse? report = await _fileAnalysisClient.GetReportAsync(reportId);
        if (report is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Report not found",
                detail: $"Report '{reportId}' does not exist");
        }

        return report;
    }


    [HttpGet("assignments/{assignmentId}/reports")]
    [ProducesResponseType(typeof(List<BuildReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<List<BuildReportResponse>>> GetLatestForAssignment(string assignmentId)
    {
        return await _fileAnalysisClient.GetLatestReportsForAssignmentAsync(assignmentId);
    }


    [HttpGet("assignments/{assignmentId}/reports/html")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK, "text/html")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ContentResult> GetLatestForAssignmentAsHtml(string assignmentId)
    {
        List<BuildReportResponse> latestReports = await _fileAnalysisClient.GetLatestReportsForAssignmentAsync(assignmentId);
        string html = _reportsHtmlRenderer.RenderAssignmentSummary(assignmentId, latestReports);

        return Content(html, "text/html; charset=utf-8");
    }
}
