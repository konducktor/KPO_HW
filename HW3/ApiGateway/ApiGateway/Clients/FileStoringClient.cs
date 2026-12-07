using System.Net;
using ApiGateway.Contracts;

namespace ApiGateway.Clients;

public class FileStoringClient : IFileStoringClient
{
    private const string ServiceName = "File Storing Service";

    private readonly HttpClient _httpClient;


    public FileStoringClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<ArtifactResponse> UploadAsync(string studentName, string assignmentId, string fileName, Stream fileContent)
    {
        using MultipartFormDataContent formContent = new MultipartFormDataContent();
        formContent.Add(new StringContent(studentName), "studentName");
        formContent.Add(new StringContent(assignmentId), "assignmentId");
        formContent.Add(new StreamContent(fileContent), "file", fileName);

        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "artifacts");
        request.Content = formContent;

        using HttpResponseMessage response = await DownstreamRequestHelper.SendAsync(_httpClient, request, ServiceName);

        if (!response.IsSuccessStatusCode)
        {
            throw await DownstreamRequestHelper.CreateUnavailableExceptionAsync(response, ServiceName);
        }

        return await DownstreamRequestHelper.ReadRequiredJsonAsync<ArtifactResponse>(response, ServiceName);
    }


    public async Task<DownloadedFile?> DownloadContentAsync(Guid artifactId)
    {
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"artifacts/{artifactId}/content");
        using HttpResponseMessage response = await DownstreamRequestHelper.SendAsync(_httpClient, request, ServiceName);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw await DownstreamRequestHelper.CreateUnavailableExceptionAsync(response, ServiceName);
        }

        byte[] content = await response.Content.ReadAsByteArrayAsync();
        string fileName = GetFileNameOrDefault(response, artifactId);

        return new DownloadedFile(fileName, content);
    }


    private static string GetFileNameOrDefault(HttpResponseMessage response, Guid artifactId)
    {
        string? fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"');

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return artifactId.ToString();
        }

        return fileName;
    }
}
