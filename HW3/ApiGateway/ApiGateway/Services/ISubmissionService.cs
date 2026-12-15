using ApiGateway.Contracts;

namespace ApiGateway.Services;

public interface ISubmissionService
{
    Task<SubmissionResponse> SubmitAsync(string studentName, string assignmentId, string fileName, Stream fileContent);
}
