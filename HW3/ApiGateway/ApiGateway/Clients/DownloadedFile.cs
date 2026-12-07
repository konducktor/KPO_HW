namespace ApiGateway.Clients;

public class DownloadedFile
{
    public DownloadedFile(string fileName, byte[] content)
    {
        FileName = fileName;
        Content = content;
    }


    public string FileName { get; }

    public byte[] Content { get; }
}
