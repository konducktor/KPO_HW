using FileStoring.Models;

namespace FileStoring.Repositories;

public interface IArtifactRepository
{
    Task AddAsync(Artifact artifact);

    Task<Artifact?> GetByIdAsync(Guid artifactId);
}
