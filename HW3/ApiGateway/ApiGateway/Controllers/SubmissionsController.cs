using ApiGateway.Contracts;
using ApiGateway.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;


    public SubmissionsController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }


    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(SubmissionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<SubmissionResponse>> Submit([FromForm] SubmitWorkRequest request)
    {
        await using Stream fileContent = request.File.OpenReadStream();

        SubmissionResponse response = await _submissionService.SubmitAsync(
            request.StudentName,
            request.AssignmentId,
            request.File.FileName,
            fileContent);

        return CreatedAtAction(nameof(ReportsController.GetById), "Reports", new { reportId = response.Report.Id }, response);
    }
}
