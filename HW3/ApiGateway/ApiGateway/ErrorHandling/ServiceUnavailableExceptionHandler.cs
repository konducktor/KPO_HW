using ApiGateway.Clients;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.ErrorHandling;

public class ServiceUnavailableExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<ServiceUnavailableExceptionHandler> _logger;


    public ServiceUnavailableExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<ServiceUnavailableExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }


    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ServiceUnavailableException? serviceUnavailableException = exception as ServiceUnavailableException;
        if (serviceUnavailableException == null)
        {
            return false;
        }

        _logger.LogError(serviceUnavailableException, "{ServiceName} is unavailable", serviceUnavailableException.ServiceName);

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = $"{serviceUnavailableException.ServiceName} unavailable",
            Detail = serviceUnavailableException.Message
        };

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }
}
