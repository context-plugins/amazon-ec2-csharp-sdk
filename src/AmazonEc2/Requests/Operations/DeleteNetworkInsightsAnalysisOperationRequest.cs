using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteNetworkInsightsAnalysis operation.
/// </summary>
public sealed record DeleteNetworkInsightsAnalysisOperationRequest
{
    public required ActionDeleteNetworkInsightsAnalysisRequest Body { get; init; }
}
