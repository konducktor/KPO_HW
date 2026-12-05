using FileAnalysis.Models;

namespace FileAnalysis.Analysis.Rules;

public abstract class ArchiveContainsFileRule : IBuildRule
{
    private readonly string[] _acceptedExtensions;


    protected ArchiveContainsFileRule(string name, params string[] acceptedExtensions)
    {
        Name = name;
        _acceptedExtensions = acceptedExtensions;
    }


    public string Name { get; }


    public RuleResult Evaluate(SubmissionFile submissionFile)
    {
        if (submissionFile.ArchiveEntryNames == null)
        {
            return RuleResult.Skipped(Name, "Archive could not be read");
        }

        List<string> matchingEntryNames = submissionFile.ArchiveEntryNames
            .Where(HasAcceptedExtension)
            .ToList();

        string acceptedExtensionsText = string.Join(" or ", _acceptedExtensions);

        if (matchingEntryNames.Count == 0)
        {
            return RuleResult.Failed(Name, $"No {acceptedExtensionsText} file found in archive");
        }

        return RuleResult.Passed(Name, $"Found {matchingEntryNames.Count} {acceptedExtensionsText} file(s), e.g. {matchingEntryNames[0]}");
    }


    private bool HasAcceptedExtension(string entryName)
    {
        return _acceptedExtensions.Any(extension => entryName.EndsWith(extension, StringComparison.OrdinalIgnoreCase));
    }
}
