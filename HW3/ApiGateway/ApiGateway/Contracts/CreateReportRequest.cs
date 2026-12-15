namespace ApiGateway.Contracts;

public class CreateReportRequest
{
    public Guid ArtifactId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string AssignmentId { get; set; } = string.Empty;
}
