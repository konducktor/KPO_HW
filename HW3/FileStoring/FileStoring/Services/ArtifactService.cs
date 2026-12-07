using FileStoring.Models;
using FileStoring.Repositories;
using FileStoring.Storage;

namespace FileStoring.Services;

public class ArtifactService : IArtifactService
{
    private readonly IArtifactRepository _artifactRepository;
    private readonly IFileStorage _fileStorage;
    private readonly ILogger<ArtifactService> _logger;


    public ArtifactService(IArtifactRepository artifactRepository, IFileStorage fileStorage, ILogger<ArtifactService> logger)
    {
        _artifactRepository = artifactRepository;
        _fileStorage = fileStorage;
        _logger = logger;
    }


    public async Task<Artifact> UploadAsync(string studentName, string assignmentId, string originalFileName, long sizeInBytes, Stream content)
    {
        Guid artifactId = Guid.NewGuid();
        string storedFileName = artifactId.ToString("N");

        await _fileStorage.SaveAsync(content, storedFileName);

        Artifact artifact = new Artifact
        {
            Id = artifactId,
            StudentName = studentName,
            AssignmentId = assignmentId,
            OriginalFileName = Path.GetFileName(originalFileName),
            StoredFileName = storedFileName,
            SizeInBytes = sizeInBytes,
            UploadedAtUtc = DateTime.UtcNow
        };

        try
        {
            await _artifactRepository.AddAsync(artifact);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to save metadata for artifact {ArtifactId}, removing stored file", artifactId);
            _fileStorage.DeleteIfExists(storedFileName);
            throw;
        }

        _logger.LogInformation(
            "Stored artifact {ArtifactId} from {StudentName} for assignment {AssignmentId} ({SizeInBytes} bytes)",
            artifactId, studentName, assignmentId, sizeInBytes);

        return artifact;
    }


    public async Task<Artifact?> GetByIdAsync(Guid artifactId)
    {
        return await _artifactRepository.GetByIdAsync(artifactId);
    }


    public async Task<ArtifactContent?> OpenContentAsync(Guid artifactId)
    {
        Artifact? artifact = await _artifactRepository.GetByIdAsync(artifactId);
        if (artifact is null)
        {
            return null;
        }

        Stream? content = _fileStorage.OpenReadIfExists(artifact.StoredFileName);
        if (content is null)
        {
            _logger.LogError("Artifact {ArtifactId} has metadata but its file {StoredFileName} is missing", artifactId, artifact.StoredFileName);
            return null;
        }

        return new ArtifactContent(artifact, content);
    }
}
