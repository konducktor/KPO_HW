namespace FileAnalysis.Clients;

public class StorageUnavailableException : Exception
{
    public StorageUnavailableException(string message) : base(message)
    {
    }


    public StorageUnavailableException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
