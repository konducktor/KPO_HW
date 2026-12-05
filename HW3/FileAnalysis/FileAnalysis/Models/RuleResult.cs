namespace FileAnalysis.Models;

public class RuleResult
{
    public string RuleName { get; set; } = string.Empty;

    public RuleOutcome Outcome { get; set; }

    public string Message { get; set; } = string.Empty;


    public static RuleResult Passed(string ruleName, string message)
    {
        return Create(ruleName, RuleOutcome.Passed, message);
    }


    public static RuleResult Failed(string ruleName, string message)
    {
        return Create(ruleName, RuleOutcome.Failed, message);
    }


    public static RuleResult Skipped(string ruleName, string message)
    {
        return Create(ruleName, RuleOutcome.Skipped, message);
    }


    private static RuleResult Create(string ruleName, RuleOutcome outcome, string message)
    {
        return new RuleResult
        {
            RuleName = ruleName,
            Outcome = outcome,
            Message = message
        };
    }
}
