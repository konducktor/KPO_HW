using FileAnalysis.Analysis.Rules;
using FileAnalysis.Models;

namespace FileAnalysis.Analysis;

public class BuildAnalyzer : IBuildAnalyzer
{
    private readonly List<IBuildRule> _rules;


    public BuildAnalyzer(IEnumerable<IBuildRule> rules)
    {
        _rules = rules.ToList();

        if (_rules.Count == 0)
        {
            throw new InvalidOperationException("At least one build rule must be registered");
        }
    }


    public AnalysisResult Analyze(byte[] submissionContent)
    {
        SubmissionFile submissionFile = new SubmissionFile(submissionContent);

        List<RuleResult> ruleResults = _rules
            .Select(rule => rule.Evaluate(submissionFile))
            .ToList();

        bool isSuccessful = ruleResults.All(result => result.Outcome == RuleOutcome.Passed);
        string summary = BuildSummary(ruleResults, isSuccessful);

        return new AnalysisResult(isSuccessful, summary, ruleResults);
    }


    private static string BuildSummary(List<RuleResult> ruleResults, bool isSuccessful)
    {
        if (isSuccessful)
        {
            return $"All {ruleResults.Count} checks passed";
        }

        int failedCount = ruleResults.Count(result => result.Outcome == RuleOutcome.Failed);
        int skippedCount = ruleResults.Count(result => result.Outcome == RuleOutcome.Skipped);

        return $"{failedCount} failed, {skippedCount} skipped out of {ruleResults.Count} checks";
    }
}
