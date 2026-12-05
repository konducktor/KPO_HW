namespace FileAnalysis.Analysis.Rules;

public class ProjectFileRule : ArchiveContainsFileRule
{
    public ProjectFileRule() : base("ProjectFile", ".csproj")
    {
    }
}
