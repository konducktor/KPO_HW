using FileStoring.Models;

namespace FileStoring.Services;

public interface IArtifactService
{
    Task<Artifact> UploadAsync(string studentName, string assignmentId, string originalFileName, long sizeInBytes, Stream content);

    Task<Artifact?> GetByIdAsync(Guid artifactId);

    Task<ArtifactContent?> OpenContentAsync(Guid artifactId);
}
