namespace ApiGateway.Contracts;

public class BuildReportResponse
{
    public Guid Id { get; set; }

    public Guid ArtifactId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string AssignmentId { get; set; } = string.Empty;

    public bool IsSuccessful { get; set; }

    public string Summary { get; set; } = string.Empty;

    public List<RuleResultResponse> RuleResults { get; set; } = new List<RuleResultResponse>();

    public DateTime CreatedAtUtc { get; set; }
}
