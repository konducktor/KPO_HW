namespace FileAnalysis.Models;

public class RuleResult
{
    public string RuleName { get; set; } = string.Empty;

    public RuleOutcome Outcome { get; set; }

    public string Message { get; set; } = string.Empty;
}
