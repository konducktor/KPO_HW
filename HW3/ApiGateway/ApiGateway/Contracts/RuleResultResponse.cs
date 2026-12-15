namespace ApiGateway.Contracts;

public class RuleResultResponse
{
    public string RuleName { get; set; } = string.Empty;

    public string Outcome { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
