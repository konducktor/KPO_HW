using ApiGateway.Clients;
using ApiGateway.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IFileAnalysisClient _fileAnalysisClient;


    public ReportsController(IFileAnalysisClient fileAnalysisClient)
    {
        _fileAnalysisClient = fileAnalysisClient;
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
}
