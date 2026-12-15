using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace FileAnalysis.ErrorHandling;

public class DatabaseUnavailableExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<DatabaseUnavailableExceptionHandler> _logger;


    public DatabaseUnavailableExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<DatabaseUnavailableExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }


    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (!IsCausedByUnavailableDatabase(exception))
        {
            return false;
        }

        _logger.LogError(exception, "Analysis database is unavailable");

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "Analysis database unavailable",
            Detail = "File Analysis Service cannot reach its database. Please try again later."
        };

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }


    private static bool IsCausedByUnavailableDatabase(Exception exception)
    {
        Exception? currentException = exception;

        while (currentException != null)
        {
            NpgsqlException? npgsqlException = currentException as NpgsqlException;
            if (npgsqlException != null && npgsqlException.IsTransient)
            {
                return true;
            }

            currentException = currentException.InnerException;
        }

        return false;
    }
}
