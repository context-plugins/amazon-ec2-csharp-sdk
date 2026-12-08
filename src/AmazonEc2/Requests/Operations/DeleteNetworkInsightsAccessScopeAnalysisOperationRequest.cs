using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteNetworkInsightsAccessScopeAnalysis operation.
/// </summary>
public sealed record DeleteNetworkInsightsAccessScopeAnalysisOperationRequest
{
    public required ActionDeleteNetworkInsightsAccessScopeAnalysisRequest Body { get; init; }
}
