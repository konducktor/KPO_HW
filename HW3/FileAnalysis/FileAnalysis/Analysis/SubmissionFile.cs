using System.IO.Compression;

namespace FileAnalysis.Analysis;

public class SubmissionFile
{
    public SubmissionFile(byte[] content)
    {
        SizeInBytes = content.Length;
        ArchiveEntryNames = TryReadArchiveEntryNames(content);
    }


    public long SizeInBytes { get; }

    public List<string>? ArchiveEntryNames { get; }

    public bool IsZipArchive => ArchiveEntryNames != null;


    private static List<string>? TryReadArchiveEntryNames(byte[] content)
    {
        try
        {
            using MemoryStream contentStream = new MemoryStream(content);
            using ZipArchive archive = new ZipArchive(contentStream, ZipArchiveMode.Read);

            return archive.Entries.Select(entry => entry.FullName).ToList();
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }
}
