using FileStoring.Contracts;
using FileStoring.Models;
using FileStoring.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileStoring.Controllers;

[ApiController]
[Route("artifacts")]
public class ArtifactsController : ControllerBase
{
    private readonly IArtifactService _artifactService;


    public ArtifactsController(IArtifactService artifactService)
    {
        _artifactService = artifactService;
    }


    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ArtifactResponse>> Upload([FromForm] UploadArtifactRequest request)
    {
        await using Stream fileContent = request.File.OpenReadStream();

        Artifact artifact = await _artifactService.UploadAsync(
            request.StudentName,
            request.AssignmentId,
            request.File.FileName,
            request.File.Length,
            fileContent);

        ArtifactResponse response = ArtifactResponse.FromArtifact(artifact);
        return CreatedAtAction(nameof(GetById), new { artifactId = artifact.Id }, response);
    }


    [HttpGet("{artifactId:guid}")]
    public async Task<ActionResult<ArtifactResponse>> GetById(Guid artifactId)
    {
        Artifact? artifact = await _artifactService.GetByIdAsync(artifactId);
        if (artifact is null)
        {
            return CreateArtifactNotFoundProblem(artifactId);
        }

        return ArtifactResponse.FromArtifact(artifact);
    }


    [HttpGet("{artifactId:guid}/content")]
    public async Task<IActionResult> DownloadContent(Guid artifactId)
    {
        ArtifactContent? artifactContent = await _artifactService.OpenContentAsync(artifactId);
        if (artifactContent is null)
        {
            return CreateArtifactNotFoundProblem(artifactId);
        }

        return File(artifactContent.Content, "application/octet-stream", artifactContent.Artifact.OriginalFileName);
    }


    private ObjectResult CreateArtifactNotFoundProblem(Guid artifactId)
    {
        return Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Artifact not found",
            detail: $"Artifact '{artifactId}' does not exist or its file is missing");
    }
}
