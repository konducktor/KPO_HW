using FileAnalysis.Models;

namespace FileAnalysis.Analysis.Rules;

public class ZipArchiveRule : IBuildRule
{
    public string Name => "ZipArchive";


    public RuleResult Evaluate(SubmissionFile submissionFile)
    {
        if (submissionFile.ArchiveEntryNames == null)
        {
            return RuleResult.Failed(Name, "File is not a valid zip archive");
        }

        return RuleResult.Passed(Name, $"Archive contains {submissionFile.ArchiveEntryNames.Count} entries");
    }
}
