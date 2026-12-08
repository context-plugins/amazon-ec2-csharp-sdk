using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeNetworkInsightsAccessScopeAnalyses operation.
/// </summary>
public sealed record DescribeNetworkInsightsAccessScopeAnalysesOperationRequest
{
    public required ActionDescribeNetworkInsightsAccessScopeAnalysesRequest Body { get; init; }
}
