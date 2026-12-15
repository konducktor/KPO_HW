namespace ApiGateway.Contracts;

public class SubmissionResponse
{
    public ArtifactResponse Artifact { get; set; } = new ArtifactResponse();

    public BuildReportResponse Report { get; set; } = new BuildReportResponse();
}
