using ApiGateway.Contracts;

namespace ApiGateway.Rendering;

public interface IReportsHtmlRenderer
{
    string RenderAssignmentSummary(string assignmentId, List<BuildReportResponse> reports);
}
