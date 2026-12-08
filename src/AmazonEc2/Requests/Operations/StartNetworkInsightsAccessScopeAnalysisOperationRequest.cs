using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the StartNetworkInsightsAccessScopeAnalysis operation.
/// </summary>
public sealed record StartNetworkInsightsAccessScopeAnalysisOperationRequest
{
    public required ActionStartNetworkInsightsAccessScopeAnalysisRequest Body { get; init; }
}
