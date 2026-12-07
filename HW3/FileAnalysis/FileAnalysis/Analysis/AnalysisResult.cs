using FileAnalysis.Models;

namespace FileAnalysis.Analysis;

public class AnalysisResult
{
    public AnalysisResult(bool isSuccessful, string summary, List<RuleResult> ruleResults)
    {
        IsSuccessful = isSuccessful;
        Summary = summary;
        RuleResults = ruleResults;
    }


    public bool IsSuccessful { get; }

    public string Summary { get; }

    public List<RuleResult> RuleResults { get; }
}
