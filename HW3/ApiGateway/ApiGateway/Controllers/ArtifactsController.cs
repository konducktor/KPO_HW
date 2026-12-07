using ApiGateway.Clients;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("artifacts")]
public class ArtifactsController : ControllerBase
{
    private readonly IFileStoringClient _fileStoringClient;


    public ArtifactsController(IFileStoringClient fileStoringClient)
    {
        _fileStoringClient = fileStoringClient;
    }


    [HttpGet("{artifactId:guid}/content")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/octet-stream")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> DownloadContent(Guid artifactId)
    {
        DownloadedFile? downloadedFile = await _fileStoringClient.DownloadContentAsync(artifactId);
        if (downloadedFile is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Artifact not found",
                detail: $"Artifact '{artifactId}' does not exist or its file is missing");
        }

        return File(downloadedFile.Content, "application/octet-stream", downloadedFile.FileName);
    }
}
