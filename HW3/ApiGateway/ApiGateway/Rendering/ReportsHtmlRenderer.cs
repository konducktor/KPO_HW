using System.Net;
using System.Text;
using ApiGateway.Contracts;

namespace ApiGateway.Rendering;

public class ReportsHtmlRenderer : IReportsHtmlRenderer
{
    private const string SuccessfulRowColor = "#c8f7c5";
    private const string FailedRowColor = "#f7c5c5";


    public string RenderAssignmentSummary(string assignmentId, List<BuildReportResponse> reports)
    {
        string encodedAssignmentId = Encode(assignmentId);
        int successfulCount = reports.Count(report => report.IsSuccessful);
        int failedCount = reports.Count - successfulCount;

        StringBuilder html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head>");
        html.AppendLine("<meta charset=\"utf-8\">");
        html.AppendLine($"<title>Reports for {encodedAssignmentId}</title>");
        html.AppendLine("</head>");
        html.AppendLine("<body>");
        html.AppendLine($"<h1>Assignment {encodedAssignmentId}</h1>");
        html.AppendLine($"<p>Students: {reports.Count}, successful builds: {successfulCount}, failed builds: {failedCount}</p>");

        if (reports.Count == 0)
        {
            html.AppendLine("<p>No submissions yet.</p>");
        }
        else
        {
            AppendReportsTable(html, reports);
        }

        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return html.ToString();
    }


    private static void AppendReportsTable(StringBuilder html, List<BuildReportResponse> reports)
    {
        html.AppendLine("<table border=\"1\" cellpadding=\"4\">");
        html.AppendLine("<tr><th>Student</th><th>Build</th><th>Summary</th><th>Checks</th><th>Checked at (UTC)</th><th>File</th></tr>");

        foreach (BuildReportResponse report in reports)
        {
            AppendReportRow(html, report);
        }

        html.AppendLine("</table>");
    }


    private static void AppendReportRow(StringBuilder html, BuildReportResponse report)
    {
        string rowColor = report.IsSuccessful ? SuccessfulRowColor : FailedRowColor;
        string buildStatus = report.IsSuccessful ? "OK" : "FAILED";

        html.AppendLine($"<tr style=\"background-color: {rowColor}\">");
        html.AppendLine($"<td>{Encode(report.StudentName)}</td>");
        html.AppendLine($"<td>{buildStatus}</td>");
        html.AppendLine($"<td>{Encode(report.Summary)}</td>");
        html.AppendLine($"<td>{RenderRuleResults(report.RuleResults)}</td>");
        html.AppendLine($"<td>{report.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}</td>");
        html.AppendLine($"<td><a href=\"/artifacts/{report.ArtifactId}/content\">download</a></td>");
        html.AppendLine("</tr>");
    }


    private static string RenderRuleResults(List<RuleResultResponse> ruleResults)
    {
        StringBuilder ruleList = new StringBuilder();
        ruleList.Append("<ul>");

        foreach (RuleResultResponse ruleResult in ruleResults)
        {
            ruleList.Append($"<li>{GetOutcomeMark(ruleResult.Outcome)} {Encode(ruleResult.RuleName)}: {Encode(ruleResult.Message)}</li>");
        }

        ruleList.Append("</ul>");
        return ruleList.ToString();
    }


    private static string GetOutcomeMark(string outcome)
    {
        switch (outcome)
        {
            case "Passed":
                return "✅";
            case "Failed":
                return "❌";
            default:
                return "-";
        }
    }


    private static string Encode(string text)
    {
        return WebUtility.HtmlEncode(text);
    }
}
