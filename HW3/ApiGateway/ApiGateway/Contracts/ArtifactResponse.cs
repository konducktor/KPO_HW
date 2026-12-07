namespace ApiGateway.Contracts;

public class ArtifactResponse
{
    public Guid Id { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string AssignmentId { get; set; } = string.Empty;

    public string OriginalFileName { get; set; } = string.Empty;

    public long SizeInBytes { get; set; }

    public DateTime UploadedAtUtc { get; set; }
}
