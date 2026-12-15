using FileAnalysis.Models;

namespace FileAnalysis.Analysis.Rules;

public interface IBuildRule
{
    string Name { get; }

    RuleResult Evaluate(SubmissionFile submissionFile);
}
