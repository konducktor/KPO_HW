namespace FileAnalysis.Models;

public class BuildReport
{
    public Guid Id { get; set; }

    public Guid ArtifactId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string AssignmentId { get; set; } = string.Empty;

    public bool IsSuccessful { get; set; }

    public string Summary { get; set; } = string.Empty;

    public List<RuleResult> RuleResults { get; set; } = new List<RuleResult>();

    public DateTime CreatedAtUtc { get; set; }
}
