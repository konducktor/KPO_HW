using ApiGateway.Contracts;

namespace ApiGateway.Clients;

public interface IFileStoringClient
{
    Task<ArtifactResponse> UploadAsync(string studentName, string assignmentId, string fileName, Stream fileContent);

    Task<DownloadedFile?> DownloadContentAsync(Guid artifactId);
}
