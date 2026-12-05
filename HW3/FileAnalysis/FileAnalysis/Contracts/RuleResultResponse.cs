using FileAnalysis.Models;

namespace FileAnalysis.Contracts;

public class RuleResultResponse
{
    public string RuleName { get; set; } = string.Empty;

    public string Outcome { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;


    public static RuleResultResponse FromRuleResult(RuleResult ruleResult)
    {
        return new RuleResultResponse
        {
            RuleName = ruleResult.RuleName,
            Outcome = ruleResult.Outcome.ToString(),
            Message = ruleResult.Message
        };
    }
}
