using FileStoring.Models;

namespace FileStoring.Contracts;

public class ArtifactResponse
{
    public Guid Id { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string AssignmentId { get; set; } = string.Empty;

    public string OriginalFileName { get; set; } = string.Empty;

    public long SizeInBytes { get; set; }

    public DateTime UploadedAtUtc { get; set; }


    public static ArtifactResponse FromArtifact(Artifact artifact)
    {
        return new ArtifactResponse
        {
            Id = artifact.Id,
            StudentName = artifact.StudentName,
            AssignmentId = artifact.AssignmentId,
            OriginalFileName = artifact.OriginalFileName,
            SizeInBytes = artifact.SizeInBytes,
            UploadedAtUtc = artifact.UploadedAtUtc
        };
    }
}
