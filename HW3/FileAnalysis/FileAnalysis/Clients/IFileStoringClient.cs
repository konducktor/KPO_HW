namespace FileAnalysis.Clients;

public interface IFileStoringClient
{
    Task<byte[]?> DownloadArtifactContentAsync(Guid artifactId);
}
