using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetNetworkInsightsAccessScopeAnalysisFindings operation.
/// </summary>
public sealed record GetNetworkInsightsAccessScopeAnalysisFindingsOperationRequest
{
    public required ActionGetNetworkInsightsAccessScopeAnalysisFindingsRequest Body { get; init; }
}
