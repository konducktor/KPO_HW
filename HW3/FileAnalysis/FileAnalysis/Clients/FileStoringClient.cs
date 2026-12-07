using System.Net;

namespace FileAnalysis.Clients;

public class FileStoringClient : IFileStoringClient
{
    private readonly HttpClient _httpClient;


    public FileStoringClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<byte[]?> DownloadArtifactContentAsync(Guid artifactId)
    {
        using HttpResponseMessage response = await SendGetRequestAsync($"artifacts/{artifactId}/content");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new StorageUnavailableException($"File Storing Service responded with status {(int)response.StatusCode}");
        }

        return await response.Content.ReadAsByteArrayAsync();
    }


    private async Task<HttpResponseMessage> SendGetRequestAsync(string relativePath)
    {
        try
        {
            return await _httpClient.GetAsync(relativePath);
        }
        catch (HttpRequestException exception)
        {
            throw new StorageUnavailableException("File Storing Service is not reachable", exception);
        }
        catch (TaskCanceledException exception)
        {
            throw new StorageUnavailableException("File Storing Service did not respond in time", exception);
        }
    }
}
