using FileAnalysis.Clients;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysis.ErrorHandling;

public class StorageUnavailableExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<StorageUnavailableExceptionHandler> _logger;


    public StorageUnavailableExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<StorageUnavailableExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }


    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        StorageUnavailableException? storageUnavailableException = exception as StorageUnavailableException;
        if (storageUnavailableException == null)
        {
            return false;
        }

        _logger.LogError(storageUnavailableException, "File Storing Service is unavailable");

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "File Storing Service unavailable",
            Detail = storageUnavailableException.Message
        };

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }
}
