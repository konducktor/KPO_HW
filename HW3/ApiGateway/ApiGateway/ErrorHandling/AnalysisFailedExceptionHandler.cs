using ApiGateway.Clients;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.ErrorHandling;

public class AnalysisFailedExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;


    public AnalysisFailedExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }


    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        AnalysisFailedException? analysisFailedException = exception as AnalysisFailedException;
        if (analysisFailedException == null)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "Submission stored, but analysis failed",
            Detail = $"The file was saved as artifact '{analysisFailedException.ArtifactId}', but it could not be analyzed: "
                + $"{analysisFailedException.Message}. Please submit the work again later."
        };
        problemDetails.Extensions["artifactId"] = analysisFailedException.ArtifactId;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }
}
