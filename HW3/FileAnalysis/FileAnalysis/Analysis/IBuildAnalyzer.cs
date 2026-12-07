namespace FileAnalysis.Analysis;

public interface IBuildAnalyzer
{
    AnalysisResult Analyze(byte[] submissionContent);
}
