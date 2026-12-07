namespace ApiGateway.Clients;

public class AnalysisFailedException : Exception
{
    public AnalysisFailedException(Guid artifactId, string message) : base(message)
    {
        ArtifactId = artifactId;
    }


    public AnalysisFailedException(Guid artifactId, string message, Exception innerException) : base(message, innerException)
    {
        ArtifactId = artifactId;
    }


    public Guid ArtifactId { get; }
}
