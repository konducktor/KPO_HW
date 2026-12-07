using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Clients;

public static class DownstreamRequestHelper
{
    public static async Task<HttpResponseMessage> SendAsync(HttpClient httpClient, HttpRequestMessage request, string serviceName)
    {
        try
        {
            return await httpClient.SendAsync(request);
        }
        catch (HttpRequestException exception)
        {
            throw new ServiceUnavailableException(serviceName, $"{serviceName} is not reachable", exception);
        }
        catch (TaskCanceledException exception)
        {
            throw new ServiceUnavailableException(serviceName, $"{serviceName} did not respond in time", exception);
        }
    }


    public static async Task<ServiceUnavailableException> CreateUnavailableExceptionAsync(HttpResponseMessage response, string serviceName)
    {
        string message = $"{serviceName} responded with status {(int)response.StatusCode}";

        string? downstreamDetail = await TryReadProblemDetailAsync(response);
        if (!string.IsNullOrWhiteSpace(downstreamDetail))
        {
            message += $": {downstreamDetail}";
        }

        return new ServiceUnavailableException(serviceName, message);
    }


    public static async Task<T> ReadRequiredJsonAsync<T>(HttpResponseMessage response, string serviceName) where T : class
    {
        T? value;

        try
        {
            value = await response.Content.ReadFromJsonAsync<T>();
        }
        catch (JsonException exception)
        {
            throw new ServiceUnavailableException(serviceName, $"{serviceName} returned an invalid response", exception);
        }

        if (value == null)
        {
            throw new ServiceUnavailableException(serviceName, $"{serviceName} returned an empty response");
        }

        return value;
    }


    private static async Task<string?> TryReadProblemDetailAsync(HttpResponseMessage response)
    {
        try
        {
            ProblemDetails? problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            return problemDetails?.Detail;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }
}
