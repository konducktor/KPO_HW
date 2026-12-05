namespace FileAnalysis.Analysis.Rules;

public class SolutionFileRule : ArchiveContainsFileRule
{
    public SolutionFileRule() : base("SolutionFile", ".sln", ".slnx")
    {
    }
}
