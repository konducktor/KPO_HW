namespace FileStoring.Storage;

public class LocalDiskFileStorage : IFileStorage
{
    private const string RootDirectoryConfigKey = "FileStorage:RootDirectory";

    private readonly string _rootDirectory;


    public LocalDiskFileStorage(IConfiguration configuration)
    {
        string? configuredRootDirectory = configuration[RootDirectoryConfigKey];
        if (string.IsNullOrWhiteSpace(configuredRootDirectory))
        {
            throw new InvalidOperationException($"Configuration value '{RootDirectoryConfigKey}' is not set");
        }

        _rootDirectory = Path.GetFullPath(configuredRootDirectory);
        Directory.CreateDirectory(_rootDirectory);
    }


    public async Task SaveAsync(Stream content, string storedFileName)
    {
        string filePath = BuildFilePath(storedFileName);
        FileStream fileStream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write);
        bool isWriteCompleted = false;

        try
        {
            await content.CopyToAsync(fileStream);
            isWriteCompleted = true;
        }
        finally
        {
            await fileStream.DisposeAsync();

            if (!isWriteCompleted)
            {
                File.Delete(filePath);
            }
        }
    }


    public Stream? OpenReadIfExists(string storedFileName)
    {
        string filePath = BuildFilePath(storedFileName);
        if (!File.Exists(filePath))
        {
            return null;
        }

        return File.OpenRead(filePath);
    }


    public void DeleteIfExists(string storedFileName)
    {
        string filePath = BuildFilePath(storedFileName);
        File.Delete(filePath);
    }


    private string BuildFilePath(string storedFileName)
    {
        bool isPlainFileName = Path.GetFileName(storedFileName) == storedFileName
            && storedFileName != "."
            && storedFileName != "..";

        if (string.IsNullOrWhiteSpace(storedFileName) || !isPlainFileName)
        {
            throw new ArgumentException("Stored file name must be a plain file name without directories", nameof(storedFileName));
        }

        return Path.Combine(_rootDirectory, storedFileName);
    }
}
