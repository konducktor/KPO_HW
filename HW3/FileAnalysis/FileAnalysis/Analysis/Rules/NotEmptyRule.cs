using FileAnalysis.Models;

namespace FileAnalysis.Analysis.Rules;

public class NotEmptyRule : IBuildRule
{
    public string Name => "NotEmpty";


    public RuleResult Evaluate(SubmissionFile submissionFile)
    {
        if (submissionFile.SizeInBytes == 0)
        {
            return RuleResult.Failed(Name, "File is empty (0 bytes)");
        }

        return RuleResult.Passed(Name, $"File size is {submissionFile.SizeInBytes} bytes");
    }
}
