using System.Net;
using ApiGateway.Contracts;

namespace ApiGateway.Clients;

public class FileAnalysisClient : IFileAnalysisClient
{
    private const string ServiceName = "File Analysis Service";

    private readonly HttpClient _httpClient;


    public FileAnalysisClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<BuildReportResponse?> CreateReportAsync(Guid artifactId, string studentName, string assignmentId)
    {
        CreateReportRequest requestBody = new CreateReportRequest
        {
            ArtifactId = artifactId,
            StudentName = studentName,
            AssignmentId = assignmentId
        };

        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "reports");
        request.Content = JsonContent.Create(requestBody);

        return await SendAndReadOptionalAsync<BuildReportResponse>(request);
    }


    public async Task<BuildReportResponse?> GetReportAsync(Guid reportId)
    {
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"reports/{reportId}");

        return await SendAndReadOptionalAsync<BuildReportResponse>(request);
    }


    public async Task<List<BuildReportResponse>> GetLatestReportsForAssignmentAsync(string assignmentId)
    {
        string escapedAssignmentId = Uri.EscapeDataString(assignmentId);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"assignments/{escapedAssignmentId}/reports");
        using HttpResponseMessage response = await DownstreamRequestHelper.SendAsync(_httpClient, request, ServiceName);

        if (!response.IsSuccessStatusCode)
        {
            throw await DownstreamRequestHelper.CreateUnavailableExceptionAsync(response, ServiceName);
        }

        return await DownstreamRequestHelper.ReadRequiredJsonAsync<List<BuildReportResponse>>(response, ServiceName);
    }


    private async Task<T?> SendAndReadOptionalAsync<T>(HttpRequestMessage request) where T : class
    {
        using HttpResponseMessage response = await DownstreamRequestHelper.SendAsync(_httpClient, request, ServiceName);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw await DownstreamRequestHelper.CreateUnavailableExceptionAsync(response, ServiceName);
        }

        return await DownstreamRequestHelper.ReadRequiredJsonAsync<T>(response, ServiceName);
    }
}
