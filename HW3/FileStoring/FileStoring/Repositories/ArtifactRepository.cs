using FileStoring.Data;
using FileStoring.Models;

namespace FileStoring.Repositories;

public class ArtifactRepository : IArtifactRepository
{
    private readonly StorageDbContext _dbContext;


    public ArtifactRepository(StorageDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    public async Task AddAsync(Artifact artifact)
    {
        _dbContext.Artifacts.Add(artifact);
        await _dbContext.SaveChangesAsync();
    }


    public async Task<Artifact?> GetByIdAsync(Guid artifactId)
    {
        return await _dbContext.Artifacts.FindAsync(artifactId);
    }
}
