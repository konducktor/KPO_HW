namespace FileAnalysis.Analysis.Rules;

public class SourceFileRule : ArchiveContainsFileRule
{
    public SourceFileRule() : base("SourceFile", ".cs")
    {
    }
}
