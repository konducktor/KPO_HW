namespace FileStoring.Storage;

public interface IFileStorage
{
    Task SaveAsync(Stream content, string storedFileName);

    Stream? OpenReadIfExists(string storedFileName);

    void DeleteIfExists(string storedFileName);
}
