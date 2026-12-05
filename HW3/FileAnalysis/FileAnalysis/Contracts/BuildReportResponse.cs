using FileAnalysis.Models;

namespace FileAnalysis.Contracts;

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


    public static BuildReportResponse FromBuildReport(BuildReport buildReport)
    {
        return new BuildReportResponse
        {
            Id = buildReport.Id,
            ArtifactId = buildReport.ArtifactId,
            StudentName = buildReport.StudentName,
            AssignmentId = buildReport.AssignmentId,
            IsSuccessful = buildReport.IsSuccessful,
            Summary = buildReport.Summary,
            RuleResults = buildReport.RuleResults.Select(RuleResultResponse.FromRuleResult).ToList(),
            CreatedAtUtc = buildReport.CreatedAtUtc
        };
    }
}
